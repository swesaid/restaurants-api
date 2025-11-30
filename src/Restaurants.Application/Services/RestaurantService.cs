using AutoMapper;
using FluentValidation;
using Restaurants.Application.DTO;
using Restaurants.Application.Interfaces;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;

namespace Restaurants.Application.Services;

internal class RestaurantService : IRestaurantService
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateRestaurantDto> _createRestaurantDtoValidator;

    public RestaurantService(IRestaurantRepository restaurantRepository, 
                             IMapper mapper, 
                             IValidator<CreateRestaurantDto> createRestaurantDtoValidator)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _createRestaurantDtoValidator = createRestaurantDtoValidator;
    }

    public async Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync()
    {
        var restaurants = await _restaurantRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
    }

    public async Task<RestaurantDto> GetRestaurantAsync(int id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        
        var restaurant = await _restaurantRepository.GetByIdAsync(id);

        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(id);
        }

        return _mapper.Map<RestaurantDto>(restaurant);
    }

    public async Task<int> CreateRestaurantAsync(CreateRestaurantDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        
        var validationResult = await _createRestaurantDtoValidator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            throw new RestaurantValidationException(validationResult.Errors);
        }
        
        var restaurant = _mapper.Map<Restaurant>(dto);
        
        int id = await _restaurantRepository.AddAsync(restaurant);
        return id;
    }
}