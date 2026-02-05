using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using ValidationException = FluentValidation.ValidationException;

namespace Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;

public class UpdateDishOfRestaurantCommandHandler : IRequestHandler<UpdateDishOfRestaurantCommand>
{
    private readonly IDishRepository _dishRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<UpdateDishOfRestaurantCommand> _validator;
    private readonly ILogger<UpdateDishOfRestaurantCommandHandler> _logger;

    public UpdateDishOfRestaurantCommandHandler(IDishRepository dishRepository, 
                                                IRestaurantRepository restaurantRepository, 
                                                IMapper mapper, 
                                                IValidator<UpdateDishOfRestaurantCommand> validator, 
                                                ILogger<UpdateDishOfRestaurantCommandHandler> logger)
    {
        _dishRepository = dishRepository;
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _validator = validator;
        _logger = logger;
    }

    public async Task Handle(UpdateDishOfRestaurantCommand request, CancellationToken cancellationToken)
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

        var dish = await _dishRepository.GetAsync(request.RestaurantId, request.Id, cancellationToken);

        if (dish is null)
        {
            throw new DishNotFoundException(request.RestaurantId, request.Id);
        }
        
        _mapper.Map(request, dish);
        
        _dishRepository.Update(dish);
        await _dishRepository.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Updated Dish with id = {DishId} for the Restaurant with id = {RestaurantId}", 
                                dish.Id,
                                dish.RestaurantId);
        
    }
}