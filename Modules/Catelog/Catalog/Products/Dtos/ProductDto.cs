namespace Catalog.Products.Dtos;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;    
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public List<string> Category { get; set; } = new();
    public string ImageFile { get; set; } = null!;
    public decimal StockQuantity { get; set; }
}
