using Restaurants.API.Middlewares;
using Restaurants.Infrastructure.DataSeeders;
using Serilog;

namespace Restaurants.API.Extensions;

internal static class WebApplicationExtensions
{
    internal static void RegisterPlumbingMiddlewares(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);
        
        app.UseSerilogRequestLogging(options =>
        {
            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
                diagnosticContext.Set("UserAgent", httpContext.Request.Headers.UserAgent.ToString());
            };
        });
        
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger(); 
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
            });
        }
        
        app.UseHttpsRedirection();
    }

    internal static async Task SeedDatabaseAsync(this WebApplication app)
    {   
        ArgumentNullException.ThrowIfNull(app);
        
        using var scope = app.Services.CreateScope();
        var dataSeeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();

        await dataSeeder.SeedAsync();
    }
}