using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Respawn;
using Restaurants.Infrastructure.Constants;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.IntegrationTests.Configurations;

[Collection("IntegrationTests")]
public abstract class IntegrationTestBase : IAsyncLifetime
{
    protected readonly CustomApiFactory Factory;
    protected readonly HttpClient Client;
    
    private static Respawner? _respawner;
    
    protected IntegrationTestBase(CustomApiFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
    }
    
    public async Task InitializeAsync()
    {
        var connectionString = Factory.DbContainer.GetConnectionString();
        await using var connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
        await connection.OpenAsync();
        
        await ExecuteDbContextAsync(async db => 
        {
            await db.Database.EnsureCreatedAsync(); 
        });

        _respawner ??= await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            TablesToIgnore = new Respawn.Graph.Table[] { "__EFMigrationsHistory" }
        });
        
        await _respawner.ResetAsync(connection);
    }

    internal async Task ExecuteDbContextAsync(Func<RestaurantDbContext, Task> action)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();
        await action(dbContext);
    }
    
    protected void AuthenticateAsUser(int userId, string role, DateOnly dateOfBirth, string country)
    {
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(TestAuthHandler.AuthenticationScheme);
        
        Client.DefaultRequestHeaders.Remove("X-Test-User-Id");
        Client.DefaultRequestHeaders.Add("X-Test-User-Id", userId.ToString());

        Client.DefaultRequestHeaders.Remove("X-Test-Role");
        Client.DefaultRequestHeaders.Add("X-Test-Role", role);
        
        Client.DefaultRequestHeaders.Remove("X-Test-Date-Of-Birth");
        Client.DefaultRequestHeaders.Add("X-Test-Date-Of-Birth", dateOfBirth.ToString(AppClaimTypes.DateOfBirthFormat));
        
        Client.DefaultRequestHeaders.Remove("X-Test-Country");
        Client.DefaultRequestHeaders.Add("X-Test-Country", country);
    }
    
    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
}