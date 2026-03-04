using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Minimal9.Models;
using Xunit;

namespace Minimal9.Tests;

public class MinimalApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public MinimalApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // テスト用にインメモリのSQLiteデータベースを使用するようにDbContextを置き換える
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<AppDbContext>(options =>
                {
                    // インメモリDBを使用
                    options.UseSqlite($"Data Source=InMemoryDb_{Guid.NewGuid()};Mode=Memory;Cache=Shared");
                });
            });
        });
    }

    [Fact]
    public async Task GetHello_ReturnsHelloWorldString()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/hello");

        response.EnsureSuccessStatusCode();
        var responseString = await response.Content.ReadAsStringAsync();

        Assert.Equal("Hello World", responseString);
    }
}
