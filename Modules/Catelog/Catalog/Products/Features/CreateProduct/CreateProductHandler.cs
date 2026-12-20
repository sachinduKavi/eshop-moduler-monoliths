using Catalog.Data;
using Catalog.Products.Dtos;
using FluentValidation;
using Shared.CQRS;

namespace Catalog.Products.Features.CreateProduct;


public record CreateProductCommand(ProductDto product): ICommand<CreateProductResult>;

public record CreateProductResult(Guid Id);

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.product.Name).NotEmpty().MinimumLength(5).WithMessage("Name is requred");
    }
}

internal class CreateProductHandler(CatalogDbContext dbContext, ILogger<CreateProductHandler> logger)
    : ICommandHandler<CreateProductCommand, CreateProductResult>
{
    public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        // Save product entity from command object 
        // Save to the database 
        // Return the result with the product ID

        logger.LogInformation("CreateProductCommandHandler.Handler call with {@command}", command);

        var product = CreateNewProduct(command.product);

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new CreateProductResult(product.Id);
    }

    private Product CreateNewProduct(ProductDto productDto)
    {
        var product = Product.Create(
            Guid.NewGuid(),
            productDto.Name,
            productDto.Category,
            productDto.Description,
            productDto.ImageFile,
            productDto.Price,
            productDto.StockQuantity
        );

        return product;
    }
}