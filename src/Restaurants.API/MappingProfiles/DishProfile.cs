using AutoMapper;
using Restaurants.API.Models;
using Restaurants.Application.Dishes.Commands.CreateDishForRestaurant;
using Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;

namespace Restaurants.API.MappingProfiles;

public class DishProfile : Profile
{
    public DishProfile()
    {
        CreateMap<CreateDishRequest, CreateDishForRestaurantCommand>()
            .ForMember(d => d.RestaurantId, opt => opt.Ignore());

        CreateMap<UpdateDishRequest, UpdateDishOfRestaurantCommand>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.RestaurantId, opt => opt.Ignore());
    }
}