using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.API.Models;
using Restaurants.Application.Common.Models;
using Restaurants.Application.Dishes.Commands.CreateDishForRestaurant;
using Restaurants.Application.Dishes.Commands.DeleteAllDishesOfRestaurant;
using Restaurants.Application.Dishes.Commands.DeleteDishOfRestaurant;
using Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Application.Dishes.Queries.GetAllDishesOfRestaurant;
using Restaurants.Application.Dishes.Queries.GetDishOfRestaurantById;
using Restaurants.Domain.Constants;
using Restaurants.Infrastructure.Constants;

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

    /// <summary>
    /// Retrieves a paged list of dishes for a specific restaurant.
    /// </summary>
    /// <param name="restaurantId">The unique identifier of the restaurant.</param>
    /// <param name="queryParameters">Parameters for pagination, sorting, and searching the dishes.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    /// <returns>A paged collection of dishes belonging to the specified restaurant.</returns>
    /// <response code="200">Returns the requested page of dishes.</response>
    /// <response code="404">If the restaurant with the given ID does not exist.</response>
    
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<DishDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public async Task<ActionResult<PagedResult<DishDto>>> GetAllDishesOfRestaurant([FromRoute] int restaurantId, 
                                                                                   [FromQuery] QueryParameters queryParameters,
                                                                                               CancellationToken cancellationToken)
    {
        var dishes = await _mediator.Send(new GetAllDishesOfRestaurantQuery(restaurantId, queryParameters), cancellationToken);
        return Ok(dishes);
    }
    
    /// <summary>
    /// Retrieves a specific dish by unique id and restaurant id.
    /// </summary>
    /// <param name="restaurantId">The unique identifier of the restaurant.</param>
    /// <param name="dishId">The unique identifier of the dish.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    /// <returns>The detailed information of the dish.</returns>

    [HttpGet("{dishId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(DishDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public async Task<ActionResult<DishDto>> GetDishOfRestaurant([FromRoute] int restaurantId, 
                                                                 [FromRoute] int dishId, 
                                                                             CancellationToken cancellationToken)
    {
        var dish = await _mediator.Send(new GetDishOfRestaurantByIdQuery(restaurantId, dishId), cancellationToken);
        return Ok(dish);
    }
    
    /// <summary>
    /// Creates a new dish for a specific restaurant.
    /// </summary>
    /// <remarks>
    /// Requires the user to have the <b>Owner</b> or <b>Admin</b> role.
    /// <br/>
    /// The user must also satisfy the <b>Age Requirement</b> (Policy: HasAllowedAgeRange).
    /// </remarks>
    /// <param name="restaurantId">The unique identifier of the restaurant.</param>
    /// <param name="request">The dish creation payload.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    /// <returns>The newly created dish.</returns>

    [HttpPost]
    [Authorize(Roles = $"{Roles.Owner},{Roles.Admin}", Policy = PolicyNames.HasAllowedAgeRange)]
    [ProducesResponseType(typeof(DishDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<ActionResult> CreateDishForRestaurant([FromRoute] int restaurantId, 
                                                            [FromBody]  CreateDishRequest request,
                                                                        CancellationToken cancellationToken)
    {
        var command = _mapper.Map<CreateDishForRestaurantCommand>(request);
        command.RestaurantId = restaurantId;
        
        int createdDishId = await _mediator.Send(command, cancellationToken);
        
        var response = _mapper.Map<DishDto>(command);
        response.Id = createdDishId;

        return CreatedAtAction(
            nameof(GetDishOfRestaurant), 
            new {restaurantId, dishId = createdDishId}, 
            response
        );
    }
    
    /// <summary>
    /// Deletes a specific dish from a restaurant.
    /// </summary>
    /// <remarks>
    /// Requires the user to have the <b>Owner</b> or <b>Admin</b> role.
    /// <br/>
    /// The user must also satisfy the <b>Age Requirement</b> (Policy: HasAllowedAgeRange).
    /// </remarks>
    /// <param name="restaurantId">The unique identifier of the restaurant.</param>
    /// <param name="dishId">The unique identifier of the dish to delete.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>

    [HttpDelete("{dishId:int}")]
    [Authorize(Roles = $"{Roles.Owner},{Roles.Admin}", Policy = PolicyNames.HasAllowedAgeRange)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<ActionResult> DeleteDishOfRestaurant([FromRoute] int restaurantId, 
                                                           [FromRoute] int dishId, 
                                                                       CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteDishOfRestaurantCommand(restaurantId, dishId), cancellationToken);
        return NoContent();
    }
    
    /// <summary>
    /// Deletes all dishes for a specific restaurant.
    /// </summary>
    /// <remarks>
    /// Requires the user to have the <b>Owner</b> or <b>Admin</b> role.
    /// <br/>
    /// The user must also satisfy the <b>Age Requirement</b> (Policy: HasAllowedAgeRange).
    /// </remarks>
    /// <param name="restaurantId">The unique identifier of the restaurant.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    /// <remarks>This operation cannot be undone.</remarks>
    
    [HttpDelete]
    [Authorize(Roles = $"{Roles.Owner},{Roles.Admin}", Policy = PolicyNames.HasAllowedAgeRange)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public async Task<ActionResult> DeleteAllDishesOfRestaurant([FromRoute] int restaurantId, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteAllDishesOfRestaurantCommand(restaurantId), cancellationToken);
        return NoContent();
    } 
    
    /// <summary>
    /// Updates an existing dish in a restaurant.
    /// </summary>
    /// <remarks>
    /// Requires the user to have the <b>Owner</b> or <b>Admin</b> role.
    /// <br/>
    /// The user must also satisfy the <b>Age Requirement</b> (Policy: HasAllowedAgeRange).
    /// </remarks>
    /// <param name="restaurantId">The unique identifier of the restaurant.</param>
    /// <param name="dishId">The unique identifier of the dish to update.</param>
    /// <param name="request">The dish update payload.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    
    [HttpPut("{dishId:int}")]
    [Authorize(Roles = $"{Roles.Owner},{Roles.Admin}", Policy = PolicyNames.HasAllowedAgeRange)] [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    
    public async Task<ActionResult> UpdateDishOfRestaurant([FromRoute] int restaurantId,
                                                           [FromRoute] int dishId,
                                                           [FromBody]  UpdateDishRequest request, 
                                                                       CancellationToken cancellationToken)
    {
        var command = _mapper.Map<UpdateDishOfRestaurantCommand>(request);
        command.Id = dishId;
        command.RestaurantId = restaurantId;

        await _mediator.Send(command, cancellationToken);
        
        return NoContent();

    }
}