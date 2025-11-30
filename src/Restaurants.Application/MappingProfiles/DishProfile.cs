using AutoMapper;
using Restaurants.Application.DTO;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.MappingProfiles;

internal class DishProfile : Profile
{
    public DishProfile()
    {
        CreateMap<Dish, DishDto>();
    }
}