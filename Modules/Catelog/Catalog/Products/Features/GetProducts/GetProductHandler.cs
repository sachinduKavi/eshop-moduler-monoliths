using Catalog.Data;
using Catalog.Products.Dtos;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;

namespace Catalog.Products.Features.GetProducts;

public record GetProductsQuery() : IQuery<GetProductResult>;

public record GetProductResult(IEnumerable<ProductDto> Products);

internal class GetProductHandler(CatalogDbContext dbContext) : IQueryHandler<GetProductsQuery, GetProductResult>
{
    public async Task<GetProductResult> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        // Get products uing dbContext
        // Return results

        var products = await dbContext.Products.AsNoTracking().ToListAsync();
        return new GetProductResult(products.Adapt<List<ProductDto>>());
    }
}