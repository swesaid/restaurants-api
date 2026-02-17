using AutoMapper;
using Restaurants.Application.Categories.DTO;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.MappingProfiles;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryDto>();
    }
}