using AutoMapper;
using Restaurants.API.Models;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

namespace Restaurants.API.MappingProfiles;

public class RestaurantProfile : Profile
{
    public RestaurantProfile()
    {
        CreateMap<CreateRestaurantRequest, CreateRestaurantCommand>();
        CreateMap<UpdateRestaurantRequest, UpdateRestaurantCommand>();
    }
}