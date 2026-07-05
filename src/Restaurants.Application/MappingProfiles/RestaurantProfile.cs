using AutoMapper;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Domain.Entities;
using Restaurants.Domain.ValueObjects;

namespace Restaurants.Application.MappingProfiles;

public class RestaurantProfile : Profile
{
    public RestaurantProfile()
    {
        CreateMap<Address, AddressDto>()
            .ReverseMap();

        CreateMap<Restaurant, RestaurantDto>()
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category!.Name))
            .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 
                (decimal?)src.Reviews.Average(r => r.OverallRating) ?? 0m));

        CreateMap<Restaurant, RestaurantDetailsDto>()
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category!.Name))
            .ForMember(dest => dest.DishesCount, opt => opt.MapFrom(src => src.Dishes.Count))
            .ForMember(dest => dest.ReviewsCount, opt => opt.MapFrom(src => src.Reviews.Count))
            .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 
                (decimal?)src.Reviews.Average(r => r.OverallRating) ?? 0m));

        CreateMap<CreateRestaurantCommand, Restaurant>(MemberList.Source);

        CreateMap<UpdateRestaurantCommand, Restaurant>(MemberList.Source)
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForSourceMember(src => src.Id, opt => opt.DoNotValidate());
    }
}