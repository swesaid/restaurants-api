using AutoMapper;
using Restaurants.Application.Users.Commands.UpdateCurrentUser;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.MappingProfiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<UpdateCurrentUserCommand, User>(MemberList.Source)
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.UserId));
    }
}