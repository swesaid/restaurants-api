using AutoMapper;
using Restaurants.Application;

namespace Restaurants.Tests.Mapping;

public class AutoMapperConfigurationTests
{
    [Fact]
    
    public void AutoMapper_Configuration_IsValid()
    {
        // Arrange
        var configuration = new MapperConfiguration(cfg => 
        {
            cfg.AddMaps(typeof(Program).Assembly);
            cfg.AddMaps(typeof(ApplicationAssemblyReference).Assembly);
        });

        // Act, Assert
        configuration.AssertConfigurationIsValid();
    }
}