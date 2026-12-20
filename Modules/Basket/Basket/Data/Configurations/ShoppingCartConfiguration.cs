using System;
using Basket.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Basket.Data.Configurations;

public class ShoppingCartConfiguration : IEntityTypeConfiguration<ShoppingCart>
{
  public void Configure(EntityTypeBuilder<ShoppingCart> builder)
  {
    builder.HasKey(sc => sc.Id);

    builder.HasMany(sc => sc.Items)
      .WithOne()
      .HasForeignKey(i => i.ShoppingCartId);
  }
}
