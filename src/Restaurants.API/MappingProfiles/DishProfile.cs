using AutoMapper;
using Restaurants.API.Models;
using Restaurants.Application.Dishes.Commands.CreateDishForRestaurant;
using Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;
using Restaurants.Application.Dishes.DTO;

namespace Restaurants.API.MappingProfiles;

public class DishProfile : Profile
{
    public DishProfile()
    {
        CreateMap<CreateDishForRestaurantCommand, DishDto>()
            .ForMember(d => d.Id, opt => opt.Ignore());
        
        CreateMap<CreateDishRequest, CreateDishForRestaurantCommand>();
        CreateMap<UpdateDishRequest, UpdateDishOfRestaurantCommand>();
    }
}