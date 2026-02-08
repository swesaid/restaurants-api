using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Dishes.Commands.CreateDishForRestaurant;

public class CreateDishForRestaurantCommandHandler : IRequestHandler<CreateDishForRestaurantCommand, int>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IDishRepository _dishRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateDishForRestaurantCommand> _validator;
    private readonly ILogger<CreateDishForRestaurantCommandHandler> _logger;
    private readonly IRestaurantAuthorizationService _authorizationService;

    public CreateDishForRestaurantCommandHandler(IRepository<Restaurant> restaurantRepository, 
                                                 IDishRepository dishRepository, 
                                                 IMapper mapper, 
                                                 IValidator<CreateDishForRestaurantCommand> validator, 
                                                 ILogger<CreateDishForRestaurantCommandHandler> logger, 
                                                 IRestaurantAuthorizationService authorizationService)
    {
        _restaurantRepository = restaurantRepository;
        _dishRepository = dishRepository;
        _mapper = mapper;
        _validator = validator;
        _logger = logger;
        _authorizationService = authorizationService;
    }

    public async Task<int> Handle(CreateDishForRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        
        var restaurant = await _restaurantRepository.GetByIdAsync(id: request.RestaurantId, 
                                                                  track: false, 
                                                                  cancellationToken: cancellationToken);
        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(request.RestaurantId);
        }
        
        if (!_authorizationService.Authorize(restaurant))
        {
            throw new ForbiddenException("You are not authorized to create a dish for this restaurant.");
        }
        
        var dish = _mapper.Map<Dish>(request);

        await _dishRepository.AddAsync(dish, cancellationToken);
        await _dishRepository.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Created Dish with id = {DishId} for the Restaurant with id = {RestaurantId}", 
                                dish.Id,
                                dish.RestaurantId);
        return dish.Id;
    }
}