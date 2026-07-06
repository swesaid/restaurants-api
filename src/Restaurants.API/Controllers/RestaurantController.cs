using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.API.Models.Restaurant;
using Restaurants.Application.Common.Models;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.DeleteRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Application.Restaurants.Queries.GetAllRestaurants;
using Restaurants.Application.Restaurants.Queries.GetRestaurantById;
using Restaurants.Application.Users;
using Restaurants.Domain.Constants;
using Restaurants.Infrastructure.Constants;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/restaurants")]
[Authorize]

public class RestaurantController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly IUserContext _userContext;

    public RestaurantController(IMediator mediator, 
                                IMapper mapper, 
                                IUserContext userContext)
    {
        _mediator = mediator;
        _mapper = mapper;
        _userContext = userContext;
    }

    /// <summary>
    /// Retrieves a paged list of restaurants with optional filtering and sorting.
    /// </summary>
    /// <param name="queryParameters">Parameters for pagination, filtering (by category, delivery), sorting, and searching.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>`
    /// <returns>A paged collection of restaurants.</returns>
    /// <response code="200">Returns the requested page of restaurants.</response>
    
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<RestaurantDto>), StatusCodes.Status200OK)]
    
    public async Task<ActionResult<PagedResult<RestaurantDto>>> GetAllRestaurants([FromQuery] RestaurantQueryParameters queryParameters, CancellationToken cancellationToken)
    {
        var restaurants = await _mediator.Send(new GetAllRestaurantsQuery(queryParameters), cancellationToken);
        return Ok(restaurants);
    }
    
    /// <summary>
    /// Retrieves a specific restaurant by unique ID.
    /// </summary>
    /// <param name="restaurantId">The ID of the restaurant to retrieve</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    /// <returns>The requested restaurant details.</returns>
    /// <response code="200">Returns the requested restaurant</response>
    /// <response code="404">If the restaurant with the given ID was not found</response>
     
    [HttpGet("{restaurantId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RestaurantDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDetailsDto>> GetRestaurantDetails([FromRoute] int restaurantId, CancellationToken cancellationToken)
    {
       var restaurant = await _mediator.Send(new GetRestaurantByIdQuery(restaurantId), cancellationToken);
       return Ok(restaurant);
    }

    /// <summary>
    /// Creates a new restaurant.
    /// </summary>
    /// <remarks>
    /// Requires the user to have the <b>Owner</b> or <b>Admin</b> role.
    /// <br/>
    /// The user must also satisfy the <b>Age Requirement</b> (Policy: HasAllowedAgeRange).
    /// </remarks>
    /// <param name="request">The restaurant creation payload.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    /// <returns>The ID of the newly created restaurant.</returns>
    /// <response code="201">Successfully created the restaurant</response>
    /// <response code="400">If the request data is invalid (e.g. missing name, invalid email)</response>
    
    [HttpPost]
    [Authorize(Roles = $"{Roles.Owner},{Roles.Admin}", Policy = PolicyNames.HasAllowedAgeRange)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateRestaurant([FromBody] CreateRestaurantRequest request, 
                                                                 CancellationToken cancellationToken)
    {
        var command = _mapper.Map<CreateRestaurantCommand>(request);
        command.OwnerId = _userContext.UserId!.Value;
        
        int restaurantId = await _mediator.Send(command, cancellationToken);
        
        return CreatedAtAction(
            nameof(GetRestaurantDetails), 
            new {restaurantId}, 
            null
        );
    }

    /// <summary>
    /// Deletes a specific restaurant.
    /// </summary>
    /// <remarks>
    /// Requires the user to have the <b>Owner</b> or <b>Admin</b> role.
    /// <br/>
    /// The user must also satisfy the <b>Age Requirement</b> (Policy: HasAllowedAgeRange).
    /// </remarks>
    /// <param name="restaurantId">The unique identifier of the restaurant to delete.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    /// <response code="204">The restaurant was successfully deleted</response>
    /// <response code="404">If the restaurant with the given ID was not found</response>
    
    [HttpDelete("{restaurantId:int}")]
    [Authorize(Roles = $"{Roles.Owner},{Roles.Admin}", Policy = PolicyNames.HasAllowedAgeRange)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteRestaurant([FromRoute] int restaurantId, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteRestaurantCommand(restaurantId), cancellationToken);
        return NoContent();
    }
    
    /// <summary>
    /// Updates an existing restaurant.
    /// </summary>
    /// <remarks>
    /// Requires the user to have the <b>Owner</b> or <b>Admin</b> role.
    /// <br/>
    /// The user must also satisfy the <b>Age Requirement</b> (Policy: HasAllowedAgeRange).
    /// </remarks>
    /// <param name="restaurantId">The unique identifier of the restaurant to update.</param>
    /// <param name="request">The updated values for the restaurant.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    /// <response code="204">The restaurant was successfully updated</response>
    /// <response code="404">If the restaurant with the given ID was not found</response>
    /// <response code="400">If the update data is invalid</response>

    [HttpPatch("{restaurantId:int}")]
    [Authorize(Roles = $"{Roles.Owner},{Roles.Admin}", Policy = PolicyNames.HasAllowedAgeRange)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateRestaurant([FromRoute] int restaurantId, 
                                                      [FromBody]  UpdateRestaurantRequest request,
                                                                  CancellationToken cancellationToken)
    {
        var command = _mapper.Map<UpdateRestaurantCommand>(request);
        command.Id = restaurantId;
        
        await _mediator.Send(command, cancellationToken); 
        
        return NoContent();
    }
}