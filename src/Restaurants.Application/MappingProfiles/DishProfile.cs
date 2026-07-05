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

        CreateMap<CreateDishForRestaurantCommand, Dish>(MemberList.Source);

        CreateMap<UpdateDishOfRestaurantCommand, Dish>(MemberList.Source)
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForSourceMember(src => src.Id, opt => opt.DoNotValidate());
    }
}