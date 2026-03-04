using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Minimal9.Models;
using Minimal9.Components;
using Microsoft.AspNetCore.Components.Web;

/// <summary>
/// Minimal9 アプリケーションのエントリーポイント
/// アーキテクチャ: ASP.NET Core Minimal API + Razor Components SSR
///
/// このアプリケーションは以下の機能を備えています:
/// - Entity Framework Core + SQLite を使用したデータ管理
/// - Cookie認証を用いたセッション管理
/// - Razor Components を用いたサーバーサイドレンダリング (SSR)
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// --- サービスの登録 ---

// テスト環境でデータベース接続文字列を上書きできるように設定を追加
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=app.db";

// SQLite データベースコンテキストの登録
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// パスワードハッシュ化用のサービスを登録
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// 認証サービスの登録 (Cookie 認証)
// 認証されていないユーザーが制限されたページにアクセスした場合、ログインページ (/) にリダイレクトされます
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/"; // ログイン画面のパス
        options.LogoutPath = "/logout";
    });
builder.Services.AddAuthorization();

// 必要なAntiforgeryトークンサービスを追加
builder.Services.AddAntiforgery();
builder.Services.AddCascadingAuthenticationState();

// Razor Components (SSR) のサービスを登録
builder.Services.AddRazorComponents();

var app = builder.Build();

// --- データベースの初期化とシードデータの投入 ---
// アプリケーション起動時にスコープを作成して初期化処理を行う
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

    // InMemoryDbを使用する場合など、既存のコネクションを開いておく必要がある場合に対応
    dbContext.Database.OpenConnection();

    // データベースがなければ作成する
    dbContext.Database.EnsureCreated();

    // テストユーザー (admin / password) が存在しない場合のみ作成
    try
    {
        if (!dbContext.Users.Any(u => u.Username == "admin"))
        {
            var testUser = new User { Username = "admin" };
            testUser.PasswordHash = passwordHasher.HashPassword(testUser, "password");
            dbContext.Users.Add(testUser);
            dbContext.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        // テスト環境などで発生する可能性のある例外をキャッチしてログに出力
        app.Logger.LogWarning(ex, "Failed to seed database.");
    }
}

// --- ミドルウェアパイプラインの構成 ---

// 認証・認可ミドルウェアの追加
app.UseAuthentication();
app.UseAuthorization();

// Antiforgeryミドルウェアの追加
app.UseAntiforgery();

// --- エンドポイントの構成 ---

/// <summary>
/// GET /hello エンドポイントのハンドラー
/// 従来の Minimal API の動作を維持します
/// </summary>
app.MapGet("/hello", () => "Hello World");

/// <summary>
/// POST /login
/// ログイン処理を処理するエンドポイント
/// 検証に成功した場合、セッションCookieを発行して /menu へリダイレクトします
/// </summary>
app.MapPost("/login", async (
    [FromForm] string Username,
    [FromForm] string Password,
    AppDbContext dbContext,
    IPasswordHasher<User> passwordHasher,
    HttpContext context) =>
{
    var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Username == Username);

    if (user != null)
    {
        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, Password);
        if (result == PasswordVerificationResult.Success)
        {
            // ログイン成功: Cookie認証情報を生成
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = true };

            await context.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return Results.Redirect("/menu");
        }
    }

    // ログイン失敗: エラーメッセージを付けてルートへリダイレクト
    return Results.Redirect("/?ErrorMessage=ユーザー名またはパスワードが正しくありません");
});

/// <summary>
/// POST /logout
/// ログアウト処理を行うエンドポイント
/// セッションCookieを破棄してログイン画面へリダイレクトします
/// </summary>
app.MapPost("/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/");
});

/// <summary>
/// アプリケーション全体の Razor Components (SSR) のマッピング
/// </summary>
app.MapRazorComponents<App>();

app.Run();

// 結合テスト用の可視性を確保するためのパブリックな部分クラス定義
public partial class Program { }
