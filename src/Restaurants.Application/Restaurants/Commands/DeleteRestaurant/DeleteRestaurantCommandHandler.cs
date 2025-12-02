using AutoMapper;
using MediatR;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.DeleteRestaurant;

public class DeleteRestaurantCommandHandler : IRequestHandler<DeleteRestaurantCommand>
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IMapper _mapper;

    public DeleteRestaurantCommandHandler(IRestaurantRepository restaurantRepository, 
                                          IMapper mapper)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
    }

    public async Task Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        int id = request.Id;
        
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        bool isDeleted = await _restaurantRepository.DeleteAsync(id);

        if (!isDeleted)
        {
            throw new RestaurantNotFoundException(id);
        }
        
        await _restaurantRepository.SaveChangesAsync();
    }
}