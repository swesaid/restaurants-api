using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Users.DTO;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Users.Commands.AssignUserToRole;

public class AssignUserToRoleCommandHandler : IRequestHandler<AssignUserToRoleCommand, AssignUserToRoleDto>
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<AssignUserToRoleCommandHandler> _logger;
    private readonly IValidator<AssignUserToRoleCommand> _validator;

    public AssignUserToRoleCommandHandler(IUserRepository userRepository, 
                                          IMapper mapper, 
                                          ILogger<AssignUserToRoleCommandHandler> logger, 
                                          IValidator<AssignUserToRoleCommand> validator)
    {
        _userRepository = userRepository;
        _logger = logger;
        _validator = validator;
    }

    public async Task<AssignUserToRoleDto> Handle(AssignUserToRoleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        
        var user = await _userRepository.GetByIdAsync(request.UserId);
        
        if (user is null)
        {
            throw new UserNotFoundException(request.UserId);
        }
        
        var result = await _userRepository.AssignUserToRoleAsync(user, request.Role);

        if (!result.Succeeded)
        {
            throw new IdentityOperationException($"Failed to assign user with id = {request.UserId} to role {request.Role}", 
                                                   result.Errors.Select(x => x.Description)
                                                                .ToArray());
        }

        var roles = await _userRepository.GetRolesAsync(user);
        
        _logger.LogInformation("Assigned user with id = {UserId} to role {Role}", request.UserId, request.Role);
        return new AssignUserToRoleDto(user.Email!, roles);
    }
}