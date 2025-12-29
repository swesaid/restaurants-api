using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurants.API.Models;
using Restaurants.Application.Dishes.Commands.CreateDishForRestaurant;
using Restaurants.Application.Dishes.Commands.DeleteAllDishesOfRestaurant;
using Restaurants.Application.Dishes.Commands.DeleteDishOfRestaurant;
using Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Application.Dishes.Queries.GetAllDishesOfRestaurant;
using Restaurants.Application.Dishes.Queries.GetDishOfRestaurantById;

namespace Restaurants.API.Controllers;

[Route("api/restaurants/{restaurantId}/dishes")]
[ApiController]

public class DishController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    
    public DishController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DishDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public async Task<ActionResult<IEnumerable<DishDto>>> GetAllDishesOfRestaurant([FromRoute] int restaurantId)
    {
        var dishes = await _mediator.Send(new GetAllDishesOfRestaurantQuery(restaurantId));
        return Ok(dishes);
    }

    [HttpGet("{dishId:int}")]
    [ProducesResponseType(typeof(DishDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public async Task<ActionResult<DishDto>> GetDishOfRestaurant([FromRoute] int restaurantId, [FromRoute] int dishId)
    {
        var dish = await _mediator.Send(new GetDishOfRestaurantByIdQuery(restaurantId, dishId));
        return Ok(dish);
    }

    [HttpPost]
    [ProducesResponseType(typeof(DishDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<ActionResult> CreateDishForRestaurant([FromRoute] int restaurantId, 
                                                            [FromBody]  CreateDishRequest request)
    {
        var command = _mapper.Map<CreateDishForRestaurantCommand>(request);
        command.RestaurantId = restaurantId;
        
        int createdDishId = await _mediator.Send(command);
        
        var response = _mapper.Map<DishDto>(command);
        response.Id = createdDishId;

        return CreatedAtAction(
            nameof(GetDishOfRestaurant), 
            new {restaurantId, dishId = createdDishId}, 
            response
        );
    }

    [HttpDelete("{dishId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<ActionResult> DeleteDishOfRestaurant([FromRoute] int restaurantId, [FromRoute] int dishId)
    {
        await _mediator.Send(new DeleteDishOfRestaurantCommand(restaurantId, dishId));
        return NoContent();
    }
    
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public async Task<ActionResult> DeleteAllDishesOfRestaurant([FromRoute] int restaurantId)
    {
        await _mediator.Send(new DeleteAllDishesOfRestaurantCommand(restaurantId));
        return NoContent();
    } 
    
    [HttpPut("{dishId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    
    public async Task<ActionResult> UpdateDishOfRestaurant([FromRoute] int restaurantId,
                                                           [FromRoute] int dishId,
                                                           [FromBody]  UpdateDishRequest request)
    {
        var command = _mapper.Map<UpdateDishOfRestaurantCommand>(request);
        command.Id = dishId;
        command.RestaurantId = restaurantId;

        await _mediator.Send(command);
        
        return NoContent();

    }
}