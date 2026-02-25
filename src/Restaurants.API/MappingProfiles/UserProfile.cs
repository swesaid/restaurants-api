using AutoMapper;
using Restaurants.API.Models;
using Restaurants.Application.Users.Commands.UpdateCurrentUser;

namespace Restaurants.API.MappingProfiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<UpdateCurrentUserRequest, UpdateCurrentUserCommand>()
            .ForMember(dest => dest.UserId, opt => opt.Ignore());
    }
}