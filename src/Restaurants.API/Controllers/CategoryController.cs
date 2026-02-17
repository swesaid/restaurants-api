using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Categories.DTO;
using Restaurants.Application.Categories.Queries.GetAllCategories;

namespace Restaurants.API.Controllers;

[Route("api/categories")]
[ApiController]

public class CategoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoryController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    /// <summary>
    /// Retrieves all available categories.
    /// </summary>
    /// <remarks>
    /// This endpoint is primarily used to populate dropdown filters in the UI.
    /// </remarks>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    /// <returns>A list of all categories.</returns>
    /// <response code="200">Returns the full list of categories.</response>
    
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<CategoryDto>), StatusCodes.Status200OK)]
    
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAllCategories(CancellationToken cancellationToken)
    {
        var categories = await _mediator.Send(new GetAllCategoriesQuery(), cancellationToken);
        return Ok(categories);
    }
}