using Backend.Interfaces;
using Backend.Model;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

/**
 * <summary>A basic REST Controller to show the Data from the provided API</summary>
 * <param name="dataService">The <see cref="IDataService"/> which communicates with the provided API and provides new Models</param>
 */
[ApiController]
[Route("api/v1/[controller]")]
public class DataController(IDataService dataService) : ControllerBase
{
    private readonly IDataService _dataService = dataService;

    /**
     * <summary>Returns a List of <see cref="BeerListItem"/>s, which provide everything needed for the Frontend</summary>
     * <param name="sortBy">Defines what field should be sorted. Only works in tandem with the sortOrder Param"/></param>
     * <param name="sortOrder">Defines how the results should be sorted. Can be either 'asc' or 'desc'. Only works in tandem with the sortBy Param</param>
     * <param name="maxPricePerLiter">Defines a maximum Price per Liter. This filters out every result that gets over this threshold</param>
     * 
     * <returns>Returns a List of <see cref="BeerListItem"/>s</returns>
     */
    [HttpGet]
    public async Task<ActionResult<List<BeerListItem>>> GetBeers([FromQuery] string? sortBy = null, [FromQuery] string? sortOrder = null, [FromQuery] decimal? maxPricePerLiter = null)
    {
        List<BeerListItem> beers = await _dataService.GetFilteredBeersAsync(sortBy, sortOrder, maxPricePerLiter);
        return Ok(beers);
    }

    /**
     * <summary>Returns a List of <see cref="string"/>s, which provides images to show in the frontend</summary>
     * <param name="sortBy">Defines what field should be sorted. Only works in tandem with the sortOrder Param"/></param>
     * <param name="sortOrder">Defines how the results should be sorted. Can be either 'asc' or 'desc'. Only works in tandem with the sortBy Param</param>
     * <param name="maxPricePerLiter">Defines a maximum Price per Liter. This filters out every result that gets over this threshold</param>
     * 
     * <returns>Returns a List of <see cref="string"/>s with Image Links</returns>
     */
    [HttpGet("images")]
    public async Task<ActionResult<List<string>>> GetBeerImages([FromQuery] string? sortBy = null, [FromQuery] string? sortOrder = null, [FromQuery] decimal? maxPricePerLiter = null)
    {
        List<string> images = await _dataService.GetBeerImagesAsync(sortBy, sortOrder, maxPricePerLiter);
        return Ok(images);
    }
}
