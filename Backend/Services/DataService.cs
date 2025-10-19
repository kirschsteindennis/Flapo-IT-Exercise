using Backend.Interfaces;
using Backend.Model;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace Backend.Services;

public class DataService(HttpClient httpClient, ILogger<DataService> logger, IMemoryCache memoryCache) : IDataService
{
    private static readonly string _url = "https://flapotest.blob.core.windows.net/test/ProductData.json";
    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<DataService> _logger = logger;
    private readonly IMemoryCache _memoryCache = memoryCache;

    private const string CACHE_KEY = "BrandData";
    private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(30);
    private static readonly string[] _allowedSortFields = ["price"];
    private static readonly string[] _allowerdSortOrders = ["asc", "desc"];

    public async Task<List<BeerListItem>> GetFilteredBeersAsync(string? sortBy = null, string? sortOrder = null, decimal? maxPricePerLiter = null)
    {
        ValidateInputParameters(sortBy, sortOrder, maxPricePerLiter);

        List<Brand> brands = await GetApiData();
        return [.. ProcessBeers(brands, sortBy, sortOrder, maxPricePerLiter)
            .Select(beer => new BeerListItem
            {
                Image = beer.Image,
                Name = beer.BeerName,
                Brand = beer.BrandName,
                Price = beer.Price,
                ShortDescription = beer.ShortDescription,
                PricePerLiter = beer.PricePerLiter
            })];
    }

    public async Task<List<string>> GetBeerImagesAsync(string? sortBy = null, string? sortOrder = null, decimal? maxPricePerLiter = null)
    {
        ValidateInputParameters(sortBy, sortOrder, maxPricePerLiter);

        List<Brand> brands = await GetApiData();
        return [.. ProcessBeers(brands, sortBy, sortOrder, maxPricePerLiter).Select(beer => beer.Image)];
    }

    /**
     * <summary>Returns the Data from the provided API. Uses Caching to reduce the Request Load and sets the Cache to a validity of 30 Minutes (fully configurable)</summary>
     * <returns>Returns the raw API Data, deserialized to a <see cref="Brand"/> Model</returns>
     */
    private async Task<List<Brand>> GetApiData()
    {
        if (_memoryCache.TryGetValue(CACHE_KEY, out List<Brand>? cachedBrands) && cachedBrands != null)
        {
            _logger.LogInformation("Returning Data from Cache");
            return cachedBrands;
        }

        try
        {
            _logger.LogInformation("Fetching data from API");

            HttpResponseMessage response = await _httpClient.GetAsync(_url);
            response.EnsureSuccessStatusCode();

            string jsonString = await response.Content.ReadAsStringAsync();

            JsonSerializerOptions options = new()
            {
                PropertyNameCaseInsensitive = true,
                MaxDepth = 32
            };

            var brands = JsonSerializer.Deserialize<List<Brand>>(jsonString, options);

            MemoryCacheEntryOptions cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(_cacheDuration)
                .SetPriority(CacheItemPriority.Normal)
                .SetSize(brands.Count);

            _memoryCache.Set(CACHE_KEY, brands, cacheOptions);

            _logger.LogInformation($"Data successfully cached for {_cacheDuration.TotalMinutes} minutes");

            return brands;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error while calling API");
            throw;
        }
    }

    /**
     * <summary>Processes the raw data according to provided and set Arguments. Is used to translate the raw <see cref="Brand"/> data to single <see cref="BeerItem"/> data for further processing</summary>
     * <param name="brands">The raw data, which the API from <see cref="GetApiData"/> provided</param>
     * <param name="sortBy">Defines what field should be sorted. Only works in tandem with the sortOrder Param"</param>
     * <param name="sortOrder">Defines how the results should be sorted. Can be either 'asc' or 'desc'. Only works in tandem with the sortBy Param</param>
     * <param name="maxPricePerLiter">Defines a maximum Price per Liter. This filters out every result that gets over this threshold</param>
     */
    private List<BeerItem> ProcessBeers(List<Brand> brands, string? sortBy, string? sortOrder, decimal? maxPricePerLiter)
    {
        List<BeerItem> allBeers = [.. brands
            .SelectMany(brand => brand.Articles.Select(article => new BeerItem
            {
                BrandName = brand.BrandName,
                BeerName = brand.Name,
                Image = article.Image,
                Price = article.Price,
                ShortDescription = article.ShortDescription,
                PricePerUnitText = article.PricePerUnitText,
                PricePerLiter = ExtractPricePerLiter(article.PricePerUnitText)
            }))];

        List<BeerItem> filteredBeers = allBeers;
        if (maxPricePerLiter.HasValue)
        {
            filteredBeers = [.. allBeers
                .Where(beer => beer.PricePerLiter <= maxPricePerLiter.Value)];
            _logger.LogInformation($"Applied price filter: max {maxPricePerLiter}€/Liter");
        }

        var sortedBeers = filteredBeers;
        if (!string.IsNullOrEmpty(sortBy))
        {
            sortedBeers = SortBeers(filteredBeers, sortBy, sortOrder);
            _logger.LogInformation($"Applied sorting: {sortBy} {sortOrder}");
        }

        return sortedBeers;
    }

    /**
     * <summary>Processes the raw data according to provided and set Arguments. Is used to translate the raw <see cref="Brand"/> data to single <see cref="BeerItem"/> data for further processing</summary>
     * <param name="beers">This is the already filtered List, created inside of <see cref="ProcessBeers(List{Brand}, string?, string?, decimal?)"/></param>
     * <param name="sortBy">Defines what field should be sorted. Only works in tandem with the sortOrder Param"</param>
     * <param name="sortOrder">Defines how the results should be sorted. Can be either 'asc' or 'desc'. Only works in tandem with the sortBy Param</param>
     * <returns>Returns a sorted List of <see cref="BeerItem"/>s</returns>
     */
    private static List<BeerItem> SortBeers(List<BeerItem> beers, string? sortBy, string? sortOrder)
    {
        bool isAscending = string.Equals(sortOrder, "asc", StringComparison.OrdinalIgnoreCase) ? false : true;

        return sortBy?.ToLower() switch
        {
            "name" => isAscending
                ? [.. beers.OrderBy(b => b.BeerName)]
                : [.. beers.OrderByDescending(b => b.BeerName)],
            "brand" => isAscending
                ? [.. beers.OrderBy(b => b.BrandName)]
                : [.. beers.OrderByDescending(b => b.BrandName)],
            "price" => isAscending
                ? [.. beers.OrderBy(b => b.Price)]
                : [.. beers.OrderByDescending(b => b.Price)],
            _ => isAscending
                ? [.. beers.OrderBy(b => b.PricePerLiter)]
                : [.. beers.OrderByDescending(b => b.PricePerLiter)]
        };
    }

    /**
     * <summary>Extracts the Price per Liter from the <see cref="BeerItem.PricePerUnitText"/></summary>
     * <param name="pricePerUnitText">Takes the String from <see cref="BeerItem.PricePerUnitText"/> and extracts the price per liter from it</param>
     * <returns>Returns a decimal value, extracted from the text. If the Process fails, it returns the MaxValue of a decimal</returns>
     */
    private static decimal ExtractPricePerLiter(string pricePerUnitText)
    {
        try
        {
            if (string.IsNullOrEmpty(pricePerUnitText))
                return decimal.MaxValue;

            int start = pricePerUnitText.IndexOf('(') + 1;
            int end = pricePerUnitText.IndexOf("€/Liter", StringComparison.Ordinal);
            if (start < 1 || end <= start)
                return decimal.MaxValue;

            string priceText = pricePerUnitText.Substring(start, end - start).Trim();

            priceText = priceText.Replace("€", "").Trim().Replace(",", ".");

            if (decimal.TryParse(priceText, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal result))
                return result;

            return decimal.MaxValue;
        }
        catch
        {
            return decimal.MaxValue;
        }
    }

    /**
     * <summary>Validates the Input Parameters and ensures, that they are configured correctly, if set. Also ensures, that sortBy and sortOrder works in tandem.</summary>
     * <param name="sortBy">Defines what field should be sorted. Only works in tandem with the sortOrder Param"</param>
     * <param name="sortOrder">Defines how the results should be sorted. Can be either 'asc' or 'desc'. Only works in tandem with the sortBy Param</param>
     * <param name="maxPricePerLiter">Defines a maximum Price per Liter. This filters out every result that gets over this threshold</param>
     */
    private void ValidateInputParameters(string? sortBy, string? sortOrder, decimal? maxPricePerLiter)
    {
        if (!string.IsNullOrEmpty(sortBy) && !_allowedSortFields.Contains(sortBy.ToLower()))
            throw new ArgumentException($"Invalid sort field: {sortBy}.");

        if (!string.IsNullOrEmpty(sortOrder) && !_allowerdSortOrders.Contains(sortOrder.ToLower()))
            throw new ArgumentException("Invalid sort order.");

        if (!string.IsNullOrEmpty(sortBy) && string.IsNullOrEmpty(sortOrder))
            throw new ArgumentException("SortBy and SortOrder both need to be set");

        if (!string.IsNullOrEmpty(sortOrder) && string.IsNullOrEmpty(sortBy))
            throw new ArgumentException("SortBy and SortOrder both need to be set");

        if (maxPricePerLiter.HasValue && maxPricePerLiter < 0)
            throw new ArgumentException("Max Price per Liter cannot be negative");
    }
}

/**
 * <summary>A temporary Mapping Class, that helps to convert the Data from <see cref="DataService.GetApiData()"/> to a better reusable format</summary>
 */
internal class BeerItem
{
    public string BrandName { get; set; } = string.Empty;
    public string BeerName { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ShortDescription { get; set; } = string.Empty;
    public string PricePerUnitText { get; set; } = string.Empty;
    public decimal PricePerLiter { get; set; }
}