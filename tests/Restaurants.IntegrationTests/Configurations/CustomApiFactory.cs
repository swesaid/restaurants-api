using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Infrastructure.Persistence;
using Testcontainers.MsSql;

namespace Restaurants.IntegrationTests.Configurations;

public class CustomApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public MsSqlContainer DbContainer { get; } = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")        
                                                        .WithPassword("StrongPassword123!")
                                                        .Build();
    
    public async Task InitializeAsync()
    {
        await DbContainer.StartAsync();
    }
    
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        
        builder.ConfigureTestServices(services =>
        {
            var dbDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<RestaurantDbContext>));
            if (dbDescriptor is not null)
            {
                services.Remove(dbDescriptor);
            }

            services.AddDbContext<RestaurantDbContext>(options => 
                options.UseSqlServer(DbContainer.GetConnectionString()));
            
            services.AddAuthentication(TestAuthHandler.AuthenticationScheme)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthHandler.AuthenticationScheme, _ => { });

            services.Configure<AuthenticationOptions>(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.AuthenticationScheme;
                options.DefaultChallengeScheme = TestAuthHandler.AuthenticationScheme;
            });
        });
    }
    
    public new async Task DisposeAsync() => await DbContainer.DisposeAsync();
}