using System.Net.Http.Headers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Respawn;
using Restaurants.Domain.Entities;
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

    private async Task ExecuteScopeAsync<TService>(Func<TService, Task> action) where TService : notnull
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<TService>();
        await action(service);
    }

    private async Task ExecuteScopesAsync<T1, T2>(Func<T1, T2, Task> action) where T1 : notnull where T2 : notnull
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var service1 = scope.ServiceProvider.GetRequiredService<T1>();
        var service2 = scope.ServiceProvider.GetRequiredService<T2>();
        await action(service1, service2);
    }
    
    private protected Task ExecuteDbContextAsync(Func<RestaurantDbContext, Task> action)
        => ExecuteScopeAsync(action);
    
    private protected Task ExecuteIdentityAsync(Func<UserManager<User>, RoleManager<IdentityRole<int>>, Task> action)
        => ExecuteScopesAsync(action);

    private protected Task ExecuteRoleManagerAsync(Func<RoleManager<IdentityRole<int>>, Task> action)
        => ExecuteScopeAsync(action);
    
    private protected Task ExecuteUserManagerAsync(Func<UserManager<User>, Task> action)
        => ExecuteScopeAsync(action);
    
    protected void AuthenticateAsUser(int userId, string role)
    {
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(TestAuthHandler.AuthenticationScheme);
        
        Client.DefaultRequestHeaders.Remove("X-Test-User-Id");
        Client.DefaultRequestHeaders.Add("X-Test-User-Id", userId.ToString());

        Client.DefaultRequestHeaders.Remove("X-Test-Role");
        Client.DefaultRequestHeaders.Add("X-Test-Role", role);
    }
    
    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
}