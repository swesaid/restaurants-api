using Restaurants.Domain.Entities;

namespace Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;

internal class CategoryBuilder
{
    private readonly Category _category = new Category
    {
        Name = "Default Category",
    };
    
    internal CategoryBuilder WithId(int id)
    {
        _category.Id = id;
        return this;
    }
    
    internal CategoryBuilder WithName(string name)
    {
        _category.Name = name;
        return this;
    }
    
    internal Category Build() => _category;
}