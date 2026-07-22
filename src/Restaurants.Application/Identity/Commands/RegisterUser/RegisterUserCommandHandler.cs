using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Users;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Identity.Commands.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<RegisterUserCommandHandler> _logger;

    public RegisterUserCommandHandler(IUserRepository userRepository, 
                                      IMapper mapper, 
                                      ILogger<RegisterUserCommandHandler> logger)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var user = _mapper.Map<User>(request);
        var registrationResult = await _userRepository.RegisterAsync(user, request.Password, request.IsOwner, cancellationToken);

        if (!registrationResult.Succeeded)
        {
            throw new IdentityOperationException("Registration failed.", registrationResult.Errors);
        }
        
        _logger.LogUserRegistrationSuccess(user.Id, user.Email!, request.IsOwner);
    }
}