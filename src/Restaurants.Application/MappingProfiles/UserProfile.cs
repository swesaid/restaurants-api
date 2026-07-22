using AutoMapper;
using Restaurants.Application.Identity.Commands.RegisterUser;
using Restaurants.Application.Users.Commands.UpdateCurrentUser;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.MappingProfiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<UpdateCurrentUserCommand, User>(MemberList.Source)
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.UserId));
        
        CreateMap<RegisterUserCommand, User>(MemberList.Source)
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ForSourceMember(src => src.Password, opt => opt.DoNotValidate())
            .ForSourceMember(src => src.IsOwner, opt => opt.DoNotValidate());
    }
}