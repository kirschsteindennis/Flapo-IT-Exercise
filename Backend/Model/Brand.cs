namespace Backend.Model;

public class Brand
{
    public int Id { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? DescriptionText { get; set; }

    public List<Article> Articles { get; set; } = [];
}
