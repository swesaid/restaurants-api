using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Users.Commands.UpdateCurrentUser;

public class UpdateCurrentUserCommandHandler : IRequestHandler<UpdateCurrentUserCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateCurrentUserCommandHandler> _logger;

    public UpdateCurrentUserCommandHandler(IUserRepository userRepository, 
                                           IMapper mapper, 
                                           ILogger<UpdateCurrentUserCommandHandler> logger)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task Handle(UpdateCurrentUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var user = await _userRepository.GetByIdAsync(request.UserId);

        if (user is null)
        {
            throw new UserNotFoundException(request.UserId);
        }
        
        _mapper.Map(request, user);
        
        var updateResult = await _userRepository.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            throw new IdentityValidationException("Failed to update user", updateResult.Errors);
        }
        
        _logger.LogInformation("User with id = {UserId} has been updated", request.UserId);
    }
}