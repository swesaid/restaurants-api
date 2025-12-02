using AutoMapper;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.MappingProfiles;

internal class DishProfile : Profile
{
    public DishProfile()
    {
        CreateMap<Dish, DishDto>();
    }
}