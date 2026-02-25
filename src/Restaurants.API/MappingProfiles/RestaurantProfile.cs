using AutoMapper;
using Restaurants.API.Models;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

namespace Restaurants.API.MappingProfiles;

public class RestaurantProfile : Profile
{
    public RestaurantProfile()
    {
        CreateMap<CreateRestaurantRequest, CreateRestaurantCommand>()
            .ForMember(dest => dest.OwnerId, opt => opt.Ignore());
        
        CreateMap<UpdateRestaurantRequest, UpdateRestaurantCommand>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}