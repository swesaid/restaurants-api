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

app.RegisterPlumbingMiddlewares();

await app.SeedDatabaseAsync();

app.MapGroup("api/identity")
   .MapIdentityApi<User>();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
