using System.Reflection;
using Microsoft.OpenApi;
using Restaurants.API.Contexts;
using Restaurants.Application;
using Restaurants.Application.Users;

namespace Restaurants.API.Extensions;

internal static class ServiceCollectionExtensions
{
    internal static void AddPresentation(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        
        services.AddControllers();
        
        var apiAssembly = typeof(Program).Assembly;
        var applicationAssembly = typeof(ApplicationAssemblyReference).Assembly;
        
        services.AddEndpointsApiExplorer();
        
        ConfigureSwagger(services, apiAssembly);
        
        services.AddAutoMapper(apiAssembly, applicationAssembly);
        
        services.AddAuthentication();
        
        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();

    }

    private static void ConfigureSwagger(IServiceCollection services, Assembly apiAssembly)
    {
        ArgumentNullException.ThrowIfNull(apiAssembly);
        
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Restaurant Management API",
                Version = "v1",
                Description = "Professional API for managing restaurants.",
            });

            var xmlFilename = $"{apiAssembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);

            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            options.AddSecurityDefinition("bearerAuth", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecuritySchemeReference("bearerAuth", document),
                    new List<string>()
                }
            });
        });
    }
}