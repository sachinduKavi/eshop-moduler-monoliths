using Catalog.Data;
using Catalog.Products.Dtos;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;
using Shared.Pagination;

namespace Catalog.Products.Features.GetProducts;

public record GetProductsQuery(PaginationRequest PaginationRequest) : IQuery<GetProductResult>;

public record GetProductResult(PaginationResult<ProductDto> Products);

internal class GetProductHandler(CatalogDbContext dbContext) : IQueryHandler<GetProductsQuery, GetProductResult>
{
    public async Task<GetProductResult> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        // Get products uing dbContext
        // Return results

        var pageIndex = query.PaginationRequest.pageIndex;
        var pageSize = query.PaginationRequest.pageSize;

        var toalCount = await dbContext.Products.LongCountAsync(cancellationToken);

        var products = await dbContext.Products
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return new GetProductResult(
            new PaginationResult<ProductDto>(
                pageIndex,
                pageSize,
                toalCount,
                products.Adapt<IEnumerable<ProductDto>>()
            )
        );
    }
}