using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandHandler : IRequestHandler<UpdateRestaurantCommand>
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<UpdateRestaurantCommand> _updateRestaurantCommandValidator;
    private readonly ILogger<UpdateRestaurantCommandHandler> _logger;

    public UpdateRestaurantCommandHandler(IRestaurantRepository restaurantRepository, 
                                          IMapper mapper, 
                                          IValidator<UpdateRestaurantCommand> updateRestaurantCommandValidator, 
                                          ILogger<UpdateRestaurantCommandHandler> logger)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _updateRestaurantCommandValidator = updateRestaurantCommandValidator;
        _logger = logger;
    }
    
    public async Task Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        int id = request.Id;
        
        var validationResult = await _updateRestaurantCommandValidator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        
        var restaurant = await _restaurantRepository.GetByIdAsync(id);

        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(id);
        }
        
        _mapper.Map(request, restaurant);
        
        _restaurantRepository.Update(restaurant);
        
        await _restaurantRepository.SaveChangesAsync();
        
        _logger.LogInformation("Successfully updated Restaurant with id = {Id}", id);
    }
}