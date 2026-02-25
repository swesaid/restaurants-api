using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Users.DTO;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Users.Commands.AssignUserToRole;

public class AssignUserToRoleCommandHandler : IRequestHandler<AssignUserToRoleCommand, AssignUserToRoleDto>
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<AssignUserToRoleCommandHandler> _logger;

    public AssignUserToRoleCommandHandler(IUserRepository userRepository,
                                          ILogger<AssignUserToRoleCommandHandler> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<AssignUserToRoleDto> Handle(AssignUserToRoleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var user = await _userRepository.GetByIdAsync(request.UserId);
        
        if (user is null)
        {
            throw new UserNotFoundException(request.UserId);
        }
        
        var result = await _userRepository.AssignUserToRoleAsync(user, request.Role);

        if (!result.Succeeded)
        {
            throw new IdentityOperationException($"Failed to assign user with id = {request.UserId} to role {request.Role}", 
                                                   result.Errors);
        }

        var roles = await _userRepository.GetRolesAsync(user);
        
        _logger.LogInformation("Assigned user with id = {UserId} to role {Role}", request.UserId, request.Role);
        return new AssignUserToRoleDto(user.Email!, roles);
    }
}