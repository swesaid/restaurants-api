using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Users.Commands.UpdateCurrentUser;

public class UpdateCurrentUserCommandHandler : IRequestHandler<UpdateCurrentUserCommand>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateCurrentUserCommandHandler> _logger;
    private readonly IValidator<UpdateCurrentUserCommand> _validator;

    public UpdateCurrentUserCommandHandler(IUserContext userContext, 
                                           IUserRepository userRepository, 
                                           IMapper mapper, 
                                           ILogger<UpdateCurrentUserCommandHandler> logger, 
                                           IValidator<UpdateCurrentUserCommand> validator)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task Handle(UpdateCurrentUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var userId = _userContext.UserId;

        if (userId is null)
        {
            throw new UnauthenticatedException();
        }
        
        var user = await _userRepository.GetByIdAsync(userId.Value, cancellationToken);

        if (user is null)
        {
            throw new UserNotFoundException(userId.Value);
        }
        
        _mapper.Map(request, user);
        
        var updateResult = await _userRepository.UpdateAsync(user, cancellationToken);

        if (!updateResult.Succeeded)
        {
            var errors = updateResult.Errors.Select(e => e.Description)
                                                   .ToArray();
            
            throw new IdentityValidationException("Failed to update user", errors);
        }
        
        _logger.LogInformation("User with id = {UserId} has been updated", userId);
    }
}