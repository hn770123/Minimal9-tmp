/// <summary>
/// Minimal9 アプリケーションのエントリーポイント
/// アーキテクチャ: ASP.NET Core Minimal API
///
/// このアプリケーションは軽量なMinimal APIを使用して構成されています。
/// 複雑なMVCやコントローラーパターンを使用せず、Program.cs内に
/// 直接ルーティングとハンドラーを定義することで、シンプルかつ高速な
/// Web APIを提供します。
/// </summary>
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

/// <summary>
/// GET /hello エンドポイントのハンドラー
///
/// クライアントからのGETリクエストを受け取り、
/// 単純な「Hello World」文字列を返します。
/// </summary>
app.MapGet("/hello", () => "Hello World");

app.Run();

// 結合テスト用の可視性を確保するためのパブリックな部分クラス定義
public partial class Program { }