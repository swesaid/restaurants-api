using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.DTO;
using Restaurants.Application.Interfaces;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/restaurants")]
public class RestaurantController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRestaurants()
    {
        var restaurants = await _restaurantService.GetAllRestaurantsAsync();
        return Ok(restaurants);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRestaurantById(int id)
    {
        try
        {
            var restaurant = await _restaurantService.GetRestaurantAsync(id);
            return Ok(restaurant);
        }
        catch(Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateRestaurantAsync(CreateRestaurantDto dto)
    {
        //TODO: Add validation logic using FluentValidation
        
        int id = await _restaurantService.CreateRestaurantAsync(dto);
        return CreatedAtAction(nameof(GetRestaurantById), new { id = id }, dto);
    }
}