using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using InventoryManagement.Application.Customers.Commands.CreateCustomer;
using InventoryManagement.Application.Customers.Dtos;
using InventoryManagement.Application.Orders.Commands.CreateOrder;
using InventoryManagement.Application.Orders.Dtos;
using InventoryManagement.Application.Products.Commands.CreateProduct;
using InventoryManagement.Application.Products.Dtos;
using InventoryManagement.Domain.Enums;
using InventoryManagement.IntegrationTests.Infrastructure;

namespace InventoryManagement.IntegrationTests.Orders;

public class OrdersEndpointTests : IClassFixture<InventoryWebApplicationFactory>
{
    private readonly InventoryWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public OrdersEndpointTests(InventoryWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClientWithDb();
        _factory.UtcNow = new DateTime(2026, 6, 7, 12, 0, 0, DateTimeKind.Utc);
    }

    private async Task<int> CreateProductAsync(string name, decimal price, int stock)
    {
        var response = await _client.PostAsJsonAsync("/products", new CreateProductCommand
        {
            Name = name,
            Description = $"{name} description",
            Price = price,
            Stock = stock
        });
        response.EnsureSuccessStatusCode();
        var dto = await response.Content.ReadFromJsonAsync<ProductDto>();
        return dto!.Id;
    }

    private async Task<int> CreateCustomerAsync(CustomerLocation location = CustomerLocation.US)
    {
        var response = await _client.PostAsJsonAsync("/customers", new CreateCustomerCommand
        {
            Name = "Test Customer",
            Location = location
        });
        response.EnsureSuccessStatusCode();
        var dto = await response.Content.ReadFromJsonAsync<CustomerDto>(JsonTestOptions.Default);
        return dto!.Id;
    }

    [Fact]
    public async Task CreateOrder_ValidOrder_Returns201AndDeductsStock()
    {
        var productId = await CreateProductAsync("Monitor", 300m, 10);
        var customerId = await CreateCustomerAsync();

        var command = new CreateOrderCommand(customerId, new List<OrderItemRequest>
        {
            new(productId, 3)
        });

        var response = await _client.PostAsJsonAsync("/orders", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var order = await response.Content.ReadFromJsonAsync<CreateOrderResult>();
        order.Should().NotBeNull();
        order!.TotalValue.Should().Be(900m);

        var products = await _client.GetFromJsonAsync<List<ProductDto>>("/products");
        products!.First(p => p.Id == productId).Stock.Should().Be(7);
    }

    [Fact]
    public async Task CreateOrder_10Units_Applies20PercentVolumeDiscount()
    {
        var productId = await CreateProductAsync("Headphones", 100m, 20);
        var customerId = await CreateCustomerAsync();

        var command = new CreateOrderCommand(customerId, new List<OrderItemRequest>
        {
            new(productId, 10)
        });

        var response = await _client.PostAsJsonAsync("/orders", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var order = await response.Content.ReadFromJsonAsync<CreateOrderResult>();
        order!.TotalValue.Should().Be(800m);
    }

    [Fact]
    public async Task CreateOrder_OnBlackFriday_Applies25PercentDiscount()
    {
        _factory.UtcNow = new DateTime(2026, 11, 27, 12, 0, 0, DateTimeKind.Utc);

        var productId = await CreateProductAsync("Tablet", 400m, 5);
        var customerId = await CreateCustomerAsync();

        var command = new CreateOrderCommand(customerId, new List<OrderItemRequest>
        {
            new(productId, 1)
        });

        var response = await _client.PostAsJsonAsync("/orders", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var order = await response.Content.ReadFromJsonAsync<CreateOrderResult>();
        order!.TotalValue.Should().Be(300m);
    }

    [Fact]
    public async Task CreateOrder_EuropeanCustomer_PricesIncreasedBy15Percent()
    {
        var productId = await CreateProductAsync("Cable", 100m, 10);
        var customerId = await CreateCustomerAsync(CustomerLocation.Europe);

        var command = new CreateOrderCommand(customerId, new List<OrderItemRequest>
        {
            new(productId, 1)
        });

        var response = await _client.PostAsJsonAsync("/orders", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var order = await response.Content.ReadFromJsonAsync<CreateOrderResult>();
        order!.TotalValue.Should().Be(115m);
    }

    [Fact]
    public async Task CreateOrder_InsufficientStock_Returns422()
    {
        var productId = await CreateProductAsync("Rare Item", 500m, 2);
        var customerId = await CreateCustomerAsync();

        var command = new CreateOrderCommand(customerId, new List<OrderItemRequest>
        {
            new(productId, 10)
        });

        var response = await _client.PostAsJsonAsync("/orders", command);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task CreateOrder_CustomerNotFound_Returns404()
    {
        var productId = await CreateProductAsync("Non-existent product", 50m, 10);

        var command = new CreateOrderCommand(99999, new List<OrderItemRequest>
        {
            new(productId, 1)
        });

        var response = await _client.PostAsJsonAsync("/orders", command);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateOrder_EmptyProductList_Returns400()
    {
        var command = new CreateOrderCommand(1, new List<OrderItemRequest>());

        var response = await _client.PostAsJsonAsync("/orders", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateOrder_ZeroQuantity_Returns400()
    {
        var customerId = await CreateCustomerAsync();
        var productId = await CreateProductAsync("Some Product", 10m, 100);

        var command = new CreateOrderCommand(customerId, new List<OrderItemRequest>
        {
            new(productId, 0)
        });

        var response = await _client.PostAsJsonAsync("/orders", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
