using AutoMapper;
using Restaurants.Application.DTO;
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

        CreateMap<CreateRestaurantDto, Restaurant>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(
                src => src.Address == null ? null : new Address
                {
                    City = src.Address.City,
                    Street = src.Address.Street,
                    PostalCode = src.Address.PostalCode
                }));
    }
}