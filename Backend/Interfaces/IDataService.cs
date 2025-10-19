using Backend.Model;

namespace Backend.Interfaces;

public interface IDataService
{
    /**
     * <summary>Returns a List of <see cref="BeerListItem"/>s, which provide everything needed for the Frontend</summary>
     * <param name="sortBy">Defines what field should be sorted. Only works in tandem with the sortOrder Param"/></param>
     * <param name="sortOrder">Defines how the results should be sorted. Can be either 'asc' or 'desc'. Only works in tandem with the sortBy Param</param>
     * <param name="maxPricePerLiter">Defines a maximum Price per Liter. This filters out every result that gets over this threshold</param>
     * 
     * <returns>Returns a List of <see cref="BeerListItem"/>s</returns>
     */
    Task<List<BeerListItem>> GetFilteredBeersAsync(string? sortBy = null, string? sortOrder = null, decimal? maxPricePerLiter = null);

    /**
     * <summary>Returns a List of <see cref="string"/>s, which provides images to show in the frontend</summary>
     * <param name="sortBy">Defines what field should be sorted. Only works in tandem with the sortOrder Param"/></param>
     * <param name="sortOrder">Defines how the results should be sorted. Can be either 'asc' or 'desc'. Only works in tandem with the sortBy Param</param>
     * <param name="maxPricePerLiter">Defines a maximum Price per Liter. This filters out every result that gets over this threshold</param>
     * 
     * <returns>Returns a List of <see cref="string"/>s with Image Links</returns>
     */
    Task<List<string>> GetBeerImagesAsync(string? sortBy = null, string? sortOrder = null, decimal? maxPricePerLiter = null);
}
