using System.ComponentModel.DataAnnotations.Schema;

namespace Catalog.Products.Models
{
    [Table("product")]
    public class Product: Aggregrate<Guid>
    {
        [Column("name")]
        public string Name { get; private set; } = default!;
        [Column("category")]
        public List<string> Category { get; private set; } = new();
        [Column("description")]
        public string Description { get; private set; } = default!;
        [Column("image_file")]  
        public string ImageFile { get; private set; } = default!;
        [Column("price", TypeName = "decimal(18,2)")]
        public decimal Price { get; private set; }
        
        [Column("stock_quantity", TypeName = "decimal(18,2)")]
        public decimal StockQuantity { get; private set; }

        public static Product Create(Guid Id, string Name, List<string> Category, string Description, string ImageFile, decimal Price, decimal StockQuantity) 
        {
            Product product = new()
            {
                Id = Id,
                Name = Name,
                Category = Category,
                Description = Description,
                ImageFile = ImageFile,
                Price = Price,
                StockQuantity = StockQuantity
            };

            product.AddDomainEvent(new ProductCreatedEvent(product));
            return product;
        }

        public void Update(string Name, List<string> Category, string Description, string ImageFile, decimal Price)
        {
            ArgumentException.ThrowIfNullOrEmpty(Name, nameof(Name));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Price, nameof(Price));
            this.Name = Name;
            this.Category = Category;
            this.Description = Description;
            this.ImageFile = ImageFile;

            // TODO: if the price has change, raise a domain event to notify the change of price to other bounded contexts
           if (this.Price != Price) 
           {
                this.Price = Price;
                AddDomainEvent(new ProductPriceChangeEvent(this));
           }
        }

    }
}
