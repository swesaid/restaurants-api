using Restaurants.Domain.Entities;

namespace Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;

internal class CategoryBuilder
{
    private readonly Category _category = new Category
    {
        Name = "Default Category",
        Slug = "default-category"
    };
    
    internal CategoryBuilder WithId(int id)
    {
        _category.Id = id;
        return this;
    }
    
    internal CategoryBuilder WithName(string name)
    {
        _category.Name = name;
        _category.Slug = name.ToLower()
                             .Trim()
                             .Replace(" ", "-");
        return this;
    }
    
    internal Category Build() => _category;
}