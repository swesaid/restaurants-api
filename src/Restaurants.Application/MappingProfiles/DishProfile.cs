using AutoMapper;
using Restaurants.Application.Dishes.Commands.CreateDishForRestaurant;
using Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.MappingProfiles;

public class DishProfile : Profile
{
    public DishProfile()
    {
        CreateMap<Dish, DishDto>();
        
        CreateMap<CreateDishForRestaurantCommand, Dish>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Restaurant, opt => opt.Ignore());

        CreateMap<UpdateDishOfRestaurantCommand, Dish>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Restaurant, opt => opt.Ignore());
    }
}