using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using InventoryManagement.Application.Products.Commands.CreateProduct;
using InventoryManagement.Application.Products.Dtos;
using InventoryManagement.IntegrationTests.Infrastructure;

namespace InventoryManagement.IntegrationTests.Products;

public class ProductsEndpointTests : IClassFixture<InventoryWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductsEndpointTests(InventoryWebApplicationFactory factory)
    {
        _client = factory.CreateClientWithDb();
    }

    [Fact]
    public async Task GetProducts_EmptyDb_Returns200WithEmptyList()
    {
        var response = await _client.GetAsync("/products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public async Task CreateProduct_ValidPayload_Returns201WithProduct()
    {
        var payload = new CreateProductCommand
        {
            Name = "Laptop",
            Description = "Gaming laptop",
            Price = 1200m,
            Stock = 10
        };

        var response = await _client.PostAsJsonAsync("/products", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<ProductDto>();
        created.Should().NotBeNull();
        created!.Name.Should().Be("Laptop");
        created.Price.Should().Be(1200m);
        created.Stock.Should().Be(10);
        created.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateProduct_AppearsInGetList()
    {
        var payload = new CreateProductCommand
        {
            Name = "Keyboard",
            Description = "Mechanical keyboard",
            Price = 99.99m,
            Stock = 5
        };

        await _client.PostAsJsonAsync("/products", payload);

        var listResponse = await _client.GetFromJsonAsync<List<ProductDto>>("/products");
        listResponse.Should().Contain(p => p.Name == "Keyboard");
    }

    [Fact]
    public async Task CreateProduct_MissingName_Returns400()
    {
        var payload = new { Description = "Product without name", Price = 10m, Stock = 1 };

        var response = await _client.PostAsJsonAsync("/products", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateProduct_NegativePrice_Returns400()
    {
        var payload = new CreateProductCommand
        {
            Name = "Bad product",
            Description = "Negative price",
            Price = -5m,
            Stock = 1
        };

        var response = await _client.PostAsJsonAsync("/products", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateProduct_NameExceeds50Chars_Returns400()
    {
        var payload = new CreateProductCommand
        {
            Name = new string('A', 51),
            Description = "Too long name",
            Price = 10m,
            Stock = 1
        };

        var response = await _client.PostAsJsonAsync("/products", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateProduct_NegativeStock_Returns400()
    {
        var payload = new CreateProductCommand
        {
            Name = "Widget",
            Description = "Negative stock",
            Price = 10m,
            Stock = -1
        };

        var response = await _client.PostAsJsonAsync("/products", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
