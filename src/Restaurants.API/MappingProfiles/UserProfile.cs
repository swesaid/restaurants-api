using AutoMapper;
using Restaurants.API.Models.Identity;
using Restaurants.API.Models.User;
using Restaurants.Application.Identity.Commands.RegisterUser;
using Restaurants.Application.Users.Commands.UpdateCurrentUser;

namespace Restaurants.API.MappingProfiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<UpdateCurrentUserRequest, UpdateCurrentUserCommand>(MemberList.Source);
        CreateMap<RegisterUserRequest, RegisterUserCommand>(MemberList.Source);
    }
}