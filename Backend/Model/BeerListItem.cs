namespace Backend.Model;

public class BeerListItem : BeerListImage
{
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ShortDescription { get; set; } = string.Empty;
    public decimal PricePerLiter { get; set; }
}
