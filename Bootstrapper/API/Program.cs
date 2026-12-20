using Carter;
using Serilog;
using Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddCarterWithAssemblies(
    typeof(CatalogModule).Assembly,
    typeof(BasketModule).Assembly,
    typeof(OrderingModule).Assembly);

builder.Services
    .AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
        typeof(Program).Assembly,
        typeof(Catalog.CatalogModule).Assembly,
        typeof(Basket.BasketModule).Assembly,
        typeof(Ordering.OrderingModule).Assembly))
    .AddCatalogModule(builder.Configuration)
    .AddBasketModule(builder.Configuration)
    .AddOrderingModule(builder.Configuration);

var app = builder.Build();

app.UseSerilogRequestLogging();

app.MapCarter();

app
    .UseBasketModule()
    .UseOrderingModule()
    .UseCatalogModule();

app.Run();
