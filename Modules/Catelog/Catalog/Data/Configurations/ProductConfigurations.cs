using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalog.Data.Configurations;

public class ProductConfigurations:  IEntityTypeConfiguration<Product> 
{
    public void Configure(EntityTypeBuilder<Product> builder) 
    {
        builder.HasKey(p => p.Id);
    }
}

