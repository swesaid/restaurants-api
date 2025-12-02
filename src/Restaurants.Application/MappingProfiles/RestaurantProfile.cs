using AutoMapper;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.MappingProfiles;

internal class RestaurantProfile : Profile
{
    public RestaurantProfile()
    {
        CreateMap<Restaurant, RestaurantDto>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(
                src => src.Address == null ? null : new AddressDto
                {
                    City = src.Address.City,
                    Street = src.Address.Street,
                    PostalCode = src.Address.PostalCode
                }))
            .ForMember(dest => dest.Dishes, opt => opt.MapFrom(src => src.Dishes));

        CreateMap<CreateRestaurantCommand, Restaurant>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(
                src => src.Address == null ? null : new Address
                {
                    City = src.Address.City,
                    Street = src.Address.Street,
                    PostalCode = src.Address.PostalCode
                }));

        CreateMap<UpdateRestaurantCommand, Restaurant>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}