using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using InventoryManagement.Application.Customers.Commands.CreateCustomer;
using InventoryManagement.Application.Customers.Dtos;
using InventoryManagement.Domain.Enums;
using InventoryManagement.IntegrationTests.Infrastructure;

namespace InventoryManagement.IntegrationTests.Customers;

public class CustomersEndpointTests : IClassFixture<InventoryWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CustomersEndpointTests(InventoryWebApplicationFactory factory)
    {
        _client = factory.CreateClientWithDb();
    }

    [Fact]
    public async Task GetCustomers_EmptyDb_Returns200WithEmptyList()
    {
        var response = await _client.GetAsync("/customers");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var customers = await response.Content.ReadFromJsonAsync<List<CustomerDto>>(JsonTestOptions.Default);
        customers.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public async Task CreateCustomer_ValidPayload_Returns201WithCustomer()
    {
        var payload = new CreateCustomerCommand
        {
            Name = "Jeremy Sochan",
            Location = CustomerLocation.US
        };

        var response = await _client.PostAsJsonAsync("/customers", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CustomerDto>(JsonTestOptions.Default);
        created.Should().NotBeNull();
        created!.Name.Should().Be("Jeremy Sochan");
        created.Location.Should().Be(CustomerLocation.US);
        created.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateCustomer_AppearsInGetList()
    {
        var payload = new CreateCustomerCommand
        {
            Name = "Robert Kubica",
            Location = CustomerLocation.Europe
        };

        await _client.PostAsJsonAsync("/customers", payload);

        var listResponse = await _client.GetFromJsonAsync<List<CustomerDto>>("/customers", JsonTestOptions.Default);
        listResponse.Should().Contain(c => c.Name == "Robert Kubica");
    }

    [Fact]
    public async Task GetCustomerById_ExistingCustomer_Returns200()
    {
        var createResponse = await _client.PostAsJsonAsync("/customers", new CreateCustomerCommand
        {
            Name = "Ryoyu Kobayashi",
            Location = CustomerLocation.Asia
        });
        var created = await createResponse.Content.ReadFromJsonAsync<CustomerDto>(JsonTestOptions.Default);

        var response = await _client.GetAsync($"/customers/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var customer = await response.Content.ReadFromJsonAsync<CustomerDto>(JsonTestOptions.Default);
        customer!.Name.Should().Be("Ryoyu Kobayashi");
    }

    [Fact]
    public async Task GetCustomerById_NotFound_Returns404()
    {
        var response = await _client.GetAsync("/customers/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateCustomer_MissingName_Returns400()
    {
        var payload = new { Location = CustomerLocation.US };

        var response = await _client.PostAsJsonAsync("/customers", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateCustomer_ValidPayload_Returns200()
    {
        var createResponse = await _client.PostAsJsonAsync("/customers", new CreateCustomerCommand
        {
            Name = "Old Name",
            Location = CustomerLocation.US
        });
        var created = await createResponse.Content.ReadFromJsonAsync<CustomerDto>(JsonTestOptions.Default);

        var response = await _client.PutAsJsonAsync($"/customers/{created!.Id}", new
        {
            Name = "New Name",
            Location = CustomerLocation.Europe
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<CustomerDto>(JsonTestOptions.Default);
        updated!.Name.Should().Be("New Name");
        updated.Location.Should().Be(CustomerLocation.Europe);
    }

    [Fact]
    public async Task DeleteCustomer_WithoutOrders_Returns204()
    {
        var createResponse = await _client.PostAsJsonAsync("/customers", new CreateCustomerCommand
        {
            Name = "To Delete",
            Location = CustomerLocation.US
        });
        var created = await createResponse.Content.ReadFromJsonAsync<CustomerDto>(JsonTestOptions.Default);

        var response = await _client.DeleteAsync($"/customers/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await _client.GetAsync($"/customers/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
