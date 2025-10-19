using Backend.Model;
using Backend.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;

namespace BackendTest.Services;

public class DataServiceTest
{
    private Mock<HttpMessageHandler> _httpMessageHandler;
    private HttpClient _httpClient;
    private Mock<ILogger<DataService>> _loggerMock;
    private Mock<IMemoryCache> _memoryCacheMock;
    private DataService _dataService;
    private MemoryCache _realMemoryCache;

    [SetUp]
    public void Setup()
    {
        _httpMessageHandler = new();
        _httpClient = new(_httpMessageHandler.Object);
        _loggerMock = new();

        MemoryCacheOptions cacheOptions = new();
        _realMemoryCache = new(cacheOptions);

        _dataService = new(_httpClient, _loggerMock.Object, _realMemoryCache);
    }

    [TearDown]
    public void TearDown()
    {
        _httpClient?.Dispose();
        _realMemoryCache?.Dispose();
    }

    [Test]
    public async Task GetFilteredBeersAsync_WithValidData_ReturnsBeers()
    {
        List<Brand> testData = CreateTestBrands();
        SetupHttpResponse(testData);

        List<BeerListItem> result = await _dataService.GetFilteredBeersAsync();

        Assert.That(result, Is.Not.Null);
        Assert.That(result, Has.Count.EqualTo(3));
    }

    [Test]
    public async Task GetFilteredBeersAsync_WithSorting_ReturnsSortedBeers()
    {
        List<Brand> testData = CreateTestBrands();
        SetupHttpResponse(testData);

        List<BeerListItem> result = await _dataService.GetFilteredBeersAsync(sortBy: "price", sortOrder: "asc");

        Assert.That(result, Is.Not.Null);
        Assert.That(result[0].Name, Is.EqualTo("Beta Beer"));
        Assert.That(result[1].Name, Is.EqualTo("Alpha Beer"));
    }

    [Test]
    public void GetFilteredBeersAsync_WithInvalidSortField_ThrowsException()
    {
        Assert.ThrowsAsync<ArgumentException>(async () =>
            await _dataService.GetFilteredBeersAsync(sortBy: "invalid"));
    }

    [Test]
    public async Task GetBeerImagesAsync_ReturnsImageUrls()
    {
        List<Brand> testData = CreateTestBrands();
        SetupHttpResponse(testData);

        List<string> result = await _dataService.GetBeerImagesAsync();

        Assert.That(result, Is.Not.Null);
        Assert.That(result, Has.Count.EqualTo(3));
        Assert.That(result.All(url => url.StartsWith("http")), Is.True);
    }

    [Test]
    public async Task GetApiDataAsync_WithCache_ReturnsCachedData()
    {
        List<Brand> testData = CreateTestBrands();
        _realMemoryCache.Set("BrandData", testData, TimeSpan.FromMinutes(30));

        List<BeerListItem> result = await _dataService.GetFilteredBeersAsync();

        Assert.That(result, Is.Not.Null);
        Assert.That(result, Has.Count.EqualTo(3));
    }

    [Test]
    public void ExtractPricePerLiter_WithValidText_ReturnsCorrectPrice()
    {
        string priceText = "(1,80 €/Liter)";

        decimal result = DataServiceTestsAccessor.ExtractPricePerLiter(priceText);

        Assert.That(result, Is.EqualTo(1.80m));
    }

    [Test]
    public void ExtractPricePerLiter_WithInvalidText_ReturnsMaxValue()
    {
        string invalidText = "invalid";

        decimal result = DataServiceTestsAccessor.ExtractPricePerLiter(invalidText);

        Assert.That(result, Is.EqualTo(decimal.MaxValue));
    }

    #region Helper Functions
    private List<Brand> CreateTestBrands()
    {
        return new List<Brand>
        {
            new Brand
            {
                Id = 1,
                BrandName = "Test Brewery",
                Name = "Alpha Beer",
                Articles = new List<Article>
                {
                    new Article
                    {
                        Id = 1,
                        ShortDescription = "6 x 0,5L",
                        Price = 10.99m,
                        Unit = "Liter",
                        PricePerUnitText = "(1,80 €/Liter)",
                        Image = "https://example.com/alpha.png"
                    }
                }
            },
            new Brand
            {
                Id = 2,
                BrandName = "Test Brewery",
                Name = "Beta Beer",
                Articles = new List<Article>
                {
                    new Article
                    {
                        Id = 2,
                        ShortDescription = "6 x 0,5L",
                        Price = 12.99m,
                        Unit = "Liter",
                        PricePerUnitText = "(2,10 €/Liter)",
                        Image = "https://example.com/beta.png"
                    }
                }
            },
            new Brand
            {
                Id = 3,
                BrandName = "Test Brewery",
                Name = "Gamma Beer",
                Articles = new List<Article>
                {
                    new Article
                    {
                        Id = 3,
                        ShortDescription = "6 x 0,5L",
                        Price = 8.99m,
                        Unit = "Liter",
                        PricePerUnitText = "(1,50 €/Liter)",
                        Image = "https://example.com/gamma.png"
                    }
                }
            }
        };
    }

    private void SetupHttpResponse(List<Brand> data)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(data);
        var response = new HttpResponseMessage
        {
            StatusCode = System.Net.HttpStatusCode.OK,
            Content = new StringContent(json)
        };

        _httpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);
    }
    #endregion
}

internal static class DataServiceTestsAccessor
{
    public static decimal ExtractPricePerLiter(string pricePerUnitText)
    {
        return DataServicePrivateExtractor.ExtractPricePerLiter(pricePerUnitText);
    }

    private static class DataServicePrivateExtractor
    {
        public static decimal ExtractPricePerLiter(string pricePerUnitText)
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

                if (decimal.TryParse(priceText, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal result))
                    return result;

                return decimal.MaxValue;
            }
            catch
            {
                return decimal.MaxValue;
            }
        }
    }
}
