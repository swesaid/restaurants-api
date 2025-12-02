using AutoMapper;
using FluentValidation;
using MediatR;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, int>
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateRestaurantCommand> _createRestaurantCommandValidator;

    public CreateRestaurantCommandHandler(IRestaurantRepository restaurantRepository, 
                                          IMapper mapper, 
                                          IValidator<CreateRestaurantCommand> createRestaurantCommandValidator)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _createRestaurantCommandValidator = createRestaurantCommandValidator;
    }

    public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var validationResult = await _createRestaurantCommandValidator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new RestaurantValidationException(validationResult.Errors);
        }
        
        var restaurant = _mapper.Map<Domain.Entities.Restaurant>(request);
        
        int id = await _restaurantRepository.AddAsync(restaurant);
        
        await _restaurantRepository.SaveChangesAsync();
        
        return id;
    }
}