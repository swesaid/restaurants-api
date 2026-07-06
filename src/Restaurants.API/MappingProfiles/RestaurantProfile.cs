using AutoMapper;
using Restaurants.API.Models.Restaurant;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

namespace Restaurants.API.MappingProfiles;

public class RestaurantProfile : Profile
{
    public RestaurantProfile()
    {
        CreateMap<CreateRestaurantRequest, CreateRestaurantCommand>(MemberList.Source);
        CreateMap<UpdateRestaurantRequest, UpdateRestaurantCommand>(MemberList.Source);
    }
}