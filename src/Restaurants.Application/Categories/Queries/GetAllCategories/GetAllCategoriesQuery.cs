using MediatR;
using Restaurants.Application.Categories.DTO;

namespace Restaurants.Application.Categories.Queries.GetAllCategories;

public class GetAllCategoriesQuery : IRequest<IEnumerable<CategoryDto>>
{
    
}