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
        ArgumentNullException.ThrowIfNull(request);
        
        var validationResult = await _updateRestaurantCommandValidator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        
        var restaurant = await _restaurantRepository.GetByIdAsync(request.Id, cancellationToken);

        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(request.Id);
        }
        
        _mapper.Map(request, restaurant);
        
        _restaurantRepository.Update(restaurant);
        
        await _restaurantRepository.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Updated Restaurant with id = {Id}", request.Id);
    }
}