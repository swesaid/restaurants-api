using Restaurants.API.Extensions;
using Restaurants.Application.Extensions;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureLogging();

builder.Services.AddPresentation();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseAuthentication();

app.RegisterPlumbingMiddlewares();

if (app.Environment.EnvironmentName != "Testing")
{
   await app.SeedDatabaseAsync();
}

app.UseAuthorization();

app.MapGroup("api/identity")
   .WithTags("Identity")
   .MapIdentityApi<User>();

app.MapControllers();

await app.RunAsync();

public partial class Program { }
