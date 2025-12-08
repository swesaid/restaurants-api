using Restaurants.Application.Extensions;
using Restaurants.Infrastructure.DataSeeders;
using Restaurants.Infrastructure.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration)
);

var app = builder.Build();

app.UseSerilogRequestLogging();

var scope = app.Services.CreateScope();
var dataSeeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();

await dataSeeder.SeedAsync();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
