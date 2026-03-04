using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Minimal9.Models;

/// <summary>
/// ユーザー情報を表すエンティティクラス
/// アーキテクチャ: Entity Framework Core で使用されるデータモデル
/// </summary>
public class User
{
    /// <summary>
    /// ユーザーの一意の識別子
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ログインに使用するユーザー名
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// パスワードのハッシュ値
    /// </summary>
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
}

/// <summary>
/// アプリケーションのデータベースコンテキスト
/// アーキテクチャ: Entity Framework Core の DbContext
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>
    /// ユーザーテーブルへのアクセスを提供します
    /// </summary>
    public DbSet<User> Users { get; set; } = null!;
}
