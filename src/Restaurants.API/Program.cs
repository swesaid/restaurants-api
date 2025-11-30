using Restaurants.Application.Extensions;
using Restaurants.Infrastructure.DataSeeders;
using Restaurants.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

var scope = app.Services.CreateScope();
var dataSeeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();

await dataSeeder.SeedAsync();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
