using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, int>
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateRestaurantCommand> _createRestaurantCommandValidator;
    private readonly ILogger<CreateRestaurantCommandHandler> _logger;

    public CreateRestaurantCommandHandler(IRestaurantRepository restaurantRepository, 
                                          IMapper mapper, 
                                          IValidator<CreateRestaurantCommand> createRestaurantCommandValidator, 
                                          ILogger<CreateRestaurantCommandHandler> logger)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _createRestaurantCommandValidator = createRestaurantCommandValidator;
        _logger = logger;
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
        
        await _restaurantRepository.AddAsync(restaurant, cancellationToken);
        await _restaurantRepository.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Created Restaurant with id = {Id}", restaurant.Id);
        
        return restaurant.Id;
    }
}