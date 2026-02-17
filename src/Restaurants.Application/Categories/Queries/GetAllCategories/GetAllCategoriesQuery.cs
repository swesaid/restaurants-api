using MediatR;
using Restaurants.Application.Categories.DTO;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Categories.Queries.GetAllCategories;

public class GetAllCategoriesQuery : IRequest<IEnumerable<CategoryDto>>
{
    
}