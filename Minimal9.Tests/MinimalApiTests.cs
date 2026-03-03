using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Minimal9.Tests;

/// <summary>
/// Minimal APIエンドポイントの結合テストを定義するクラス
/// アーキテクチャ: xUnit と WebApplicationFactory を使用した結合テスト
/// </summary>
public class MinimalApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public MinimalApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    /// <summary>
    /// /hello エンドポイントが「Hello World」文字列とステータスコード 200 OK を返すことを検証するテスト
    /// </summary>
    [Fact]
    public async Task GetHello_ReturnsHelloWorldString()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/hello");

        // Assert
        response.EnsureSuccessStatusCode(); // Status Code 200-299
        var responseString = await response.Content.ReadAsStringAsync();

        Assert.Equal("Hello World", responseString);
    }
}