using AutoMapper;
using FluentValidation;
using MediatR;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandHandler : IRequestHandler<UpdateRestaurantCommand>
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<UpdateRestaurantCommand> _updateRestaurantCommandValidator;

    public UpdateRestaurantCommandHandler(IRestaurantRepository restaurantRepository, 
                                          IMapper mapper, 
                                          IValidator<UpdateRestaurantCommand> updateRestaurantCommandValidator)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _updateRestaurantCommandValidator = updateRestaurantCommandValidator;
    }
    
    public async Task Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        int id = request.Id;
        
        var validationResult = await _updateRestaurantCommandValidator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new RestaurantValidationException(validationResult.Errors);
        }
        
        var restaurant = await _restaurantRepository.GetByIdAsync(id);

        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(id);
        }
        
        _mapper.Map(request, restaurant);
        
        _restaurantRepository.Update(restaurant);
        
        await _restaurantRepository.SaveChangesAsync();
    }
}