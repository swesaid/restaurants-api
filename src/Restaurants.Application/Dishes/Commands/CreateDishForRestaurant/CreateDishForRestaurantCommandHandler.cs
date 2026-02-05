using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Dishes.Commands.CreateDishForRestaurant;

public class CreateDishForRestaurantCommandHandler : IRequestHandler<CreateDishForRestaurantCommand, int>
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IDishRepository _dishRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateDishForRestaurantCommand> _validator;
    private readonly ILogger<CreateDishForRestaurantCommandHandler> _logger;

    public CreateDishForRestaurantCommandHandler(IRestaurantRepository restaurantRepository, 
                                                 IDishRepository dishRepository, 
                                                 IMapper mapper, 
                                                 IValidator<CreateDishForRestaurantCommand> validator, 
                                                 ILogger<CreateDishForRestaurantCommandHandler> logger)
    {
        _restaurantRepository = restaurantRepository;
        _dishRepository = dishRepository;
        _mapper = mapper;
        _validator = validator;
        _logger = logger;
    }

    public async Task<int> Handle(CreateDishForRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        
        if (!await _restaurantRepository.ExistsAsync(request.RestaurantId, cancellationToken))
        {
            throw new RestaurantNotFoundException(request.RestaurantId);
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