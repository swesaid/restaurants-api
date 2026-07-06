using AutoMapper;
using Restaurants.API.Models.Dish;
using Restaurants.Application.Dishes.Commands.CreateDishForRestaurant;
using Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;

namespace Restaurants.API.MappingProfiles;

public class DishProfile : Profile
{
    public DishProfile()
    {
        CreateMap<CreateDishRequest, CreateDishForRestaurantCommand>(MemberList.Source);
        CreateMap<UpdateDishRequest, UpdateDishOfRestaurantCommand>(MemberList.Source);
    }
}