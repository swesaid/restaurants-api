using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.DeleteRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Application.Restaurants.Queries.GetAllRestaurants;
using Restaurants.Application.Restaurants.Queries.GetRestaurantById;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/restaurants")]
public class RestaurantController : ControllerBase
{
    private readonly IMediator _mediator;

    public RestaurantController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves all restaurants.
    /// </summary>
    /// <returns>A list of restaurants.</returns>
    /// <response code="200">Returns the list of all restaurants</response>
    
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RestaurantDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RestaurantDto>>> GetAllRestaurants()
    {
        var restaurants = await _mediator.Send(new GetAllRestaurantsQuery());
        return Ok(restaurants);
    }
    
    /// <summary>
    /// Retrieves a specific restaurant by unique ID.
    /// </summary>
    /// <param name="id">The ID of the restaurant to retrieve</param>
    /// <returns>The requested restaurant details.</returns>
    /// <response code="200">Returns the requested restaurant</response>
    /// <response code="404">If the restaurant with the given ID was not found</response>
     
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> GetRestaurantById([FromRoute] int id)
    {
        try
        {
            var restaurant = await _mediator.Send(new GetRestaurantByIdQuery(id));
            return Ok(restaurant);
        }
        catch(Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Creates a new restaurant.
    /// </summary>
    /// <param name="command">The restaurant creation payload.</param>
    /// <returns>The ID of the newly created restaurant.</returns>
    /// <response code="201">Successfully created the restaurant</response>
    /// <response code="400">If the request data is invalid (e.g. missing name, invalid email)</response>
    
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<IActionResult> CreateRestaurantAsync([FromBody] CreateRestaurantCommand command)
    {
        int id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetRestaurantById), new { id }, command);
    }

    /// <summary>
    /// Deletes a specific restaurant.
    /// </summary>
    /// <param name="id">The unique identifier of the restaurant to delete.</param>
    /// <response code="204">The restaurant was successfully deleted</response>
    /// <response code="404">If the restaurant with the given ID was not found</response>
    
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteRestaurant([FromRoute] int id)
    {
        try
        {
            await _mediator.Send(new DeleteRestaurantCommand(id));
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
    
    /// <summary>
    /// Updates an existing restaurant.
    /// </summary>
    /// <param name="id">The unique identifier of the restaurant to update.</param>
    /// <param name="command">The updated values for the restaurant.</param>
    /// <response code="204">The restaurant was successfully updated</response>
    /// <response code="404">If the restaurant with the given ID was not found</response>
    /// <response code="400">If the update data is invalid</response>

    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateRestaurant([FromRoute] int id, [FromBody] UpdateRestaurantCommand command)
    {
        try
        {
            command.Id = id;
            
            await _mediator.Send(command);
            
            return NoContent();
        }
        catch(Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}