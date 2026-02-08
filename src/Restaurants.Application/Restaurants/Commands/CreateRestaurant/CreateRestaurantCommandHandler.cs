using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Users;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, int>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateRestaurantCommand> _createRestaurantCommandValidator;
    private readonly ILogger<CreateRestaurantCommandHandler> _logger;
    private readonly IUserContext _userContext;

    public CreateRestaurantCommandHandler(IRepository<Restaurant> restaurantRepository, 
                                          IMapper mapper, 
                                          IValidator<CreateRestaurantCommand> createRestaurantCommandValidator, 
                                          ILogger<CreateRestaurantCommandHandler> logger, 
                                          IUserContext userContext)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _createRestaurantCommandValidator = createRestaurantCommandValidator;
        _logger = logger;
        _userContext = userContext;
    }

    public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var validationResult = await _createRestaurantCommandValidator.ValidateAsync(request, cancellationToken);
        
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        
        var restaurant = _mapper.Map<Restaurant>(request);

        if (_userContext.UserId is null)
        {
            throw new UnauthenticatedException("Cannot create a restaurant. User is not authenticated.");
        }
        
        restaurant.OwnerId = _userContext.UserId.Value;
        
        await _restaurantRepository.AddAsync(restaurant, cancellationToken);
        await _restaurantRepository.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Created Restaurant with id = {Id} for User with id = {UserId}", 
                                restaurant.Id, 
                                _userContext.UserId);
        
        return restaurant.Id;
    }
}