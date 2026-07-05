using Restaurants.API.Extensions;
using Restaurants.Application.Extensions;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Extensions;
using Serilog;

Log.Logger = new LoggerConfiguration()
   .WriteTo.Console()
   .CreateBootstrapLogger();

try
{
   Log.Information("Starting up the Restaurants API...");
   
   var builder = WebApplication.CreateBuilder(args);

   builder.ConfigureLogging();

   builder.Services.AddPresentation();
   builder.Services.AddApplication();
   builder.Services.AddInfrastructure(builder.Configuration);

   var app = builder.Build();
   
   app.RegisterPlumbingMiddlewares();

   if (app.Environment.EnvironmentName != "Testing")
   {
      await app.SeedDatabaseAsync();
   }

   app.UseAuthentication();
   app.UseAuthorization();

   app.MapGroup("api/identity")
      .WithTags("Identity")
      .MapIdentityApi<User>();

   app.MapControllers();

   await app.RunAsync();
   
}
catch (Exception ex) when (ex is not HostAbortedException)
{
   Log.Fatal(ex, "Application startup failed.");
}
finally
{
   await Log.CloseAndFlushAsync();
}

public partial class Program { }
