using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Users.Commands.RemoveUserFromRole;

public class RemoveUserFromRoleCommandHandler : IRequestHandler<RemoveUserFromRoleCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IValidator<RemoveUserFromRoleCommand> _validator;
    private readonly ILogger<RemoveUserFromRoleCommandHandler> _logger;

    public RemoveUserFromRoleCommandHandler(IUserRepository userRepository, 
                                            IValidator<RemoveUserFromRoleCommand> validator, 
                                            ILogger<RemoveUserFromRoleCommandHandler> logger)
    {
        _userRepository = userRepository;
        _validator = validator;
        _logger = logger;
    }

    public async Task Handle(RemoveUserFromRoleCommand request, CancellationToken cancellationToken)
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
        
        var result = await _userRepository.RemoveUserFromRoleAsync(user, request.Role);

        if (!result.Succeeded)
        {
            throw new IdentityOperationException("Failed to remove user from role", result.Errors.Select(x => x.Description)
                                                                                                 .ToArray());
        }
        
        _logger.LogInformation("User with id = {UserId} removed from role {Role}", request.UserId, request.Role);
    }
}