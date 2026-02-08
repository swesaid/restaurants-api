using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;

public class UpdateDishOfRestaurantCommandHandler : IRequestHandler<UpdateDishOfRestaurantCommand>
{
    private readonly IDishRepository _dishRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<UpdateDishOfRestaurantCommand> _validator;
    private readonly ILogger<UpdateDishOfRestaurantCommandHandler> _logger;
    private readonly IRestaurantAuthorizationService _authorizationService;

    public UpdateDishOfRestaurantCommandHandler(IDishRepository dishRepository, 
                                                IMapper mapper, 
                                                IValidator<UpdateDishOfRestaurantCommand> validator, 
                                                ILogger<UpdateDishOfRestaurantCommandHandler> logger, 
                                                IRestaurantAuthorizationService authorizationService)
    {
        _dishRepository = dishRepository;
        _mapper = mapper;
        _validator = validator;
        _logger = logger;
        _authorizationService = authorizationService;
    }

    public async Task Handle(UpdateDishOfRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var dish = await _dishRepository.GetByIdAsync(id: request.Id, 
                                                      include: q => q.Include(d => d.Restaurant),
                                                      track: true, 
                                                      cancellationToken: cancellationToken);
        
        if (dish?.Restaurant is null || dish.RestaurantId != request.RestaurantId)
        {
            throw new DishNotFoundException(request.RestaurantId, request.Id);
        }
        
        if (!_authorizationService.Authorize(dish.Restaurant))
        {
            throw new ForbiddenException("You are not authorized to update a dish of this restaurant.");
        }
        
        _mapper.Map(request, dish);
        
        _dishRepository.Update(dish);
        await _dishRepository.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Updated Dish with id = {DishId} for the Restaurant with id = {RestaurantId}", 
                                dish.Id,
                                dish.RestaurantId);
        
    }
}