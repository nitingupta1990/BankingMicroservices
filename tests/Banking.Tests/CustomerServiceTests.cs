using System.Net;
using Banking.Shared;
using CustomerService.API.Controllers;
using CustomerService.API.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using CustomerServiceImplementation = CustomerService.API.Services.CustomerService;

namespace Banking.Tests;

public class CustomerServiceTests
{
    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task DeleteAsync_WhenCleanupFails_RetainsCustomerAndDisposesResponse(HttpStatusCode status)
    {
        var content = new TrackingContent("cleanup failed");
        var handler = new StubHandler(() => new HttpResponseMessage(status) { Content = content });
        var store = new InMemoryCustomerStore();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://accountservice") };
        var service = new CustomerServiceImplementation(store, new StubClientFactory(client), NullLogger<CustomerServiceImplementation>.Instance);

        var exception = await Assert.ThrowsAsync<HttpRequestException>(() => service.DeleteAsync(MockData.CustomerId));

        Assert.Equal(status, exception.StatusCode);
        Assert.True(store.Customers.ContainsKey(MockData.CustomerId));
        Assert.Equal(HttpMethod.Delete, handler.Method);
        Assert.Equal($"/api/accounts/by-customer/{MockData.CustomerId}", handler.Path);
        Assert.True(content.Disposed);
    }

    [Fact]
    public async Task DeleteCustomer_WhenCleanupSucceeds_ReturnsNoContentAndRemovesCustomer()
    {
        var content = new TrackingContent("");
        var handler = new StubHandler(() => new HttpResponseMessage(HttpStatusCode.NoContent) { Content = content });
        var store = new InMemoryCustomerStore();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://accountservice") };
        var service = new CustomerServiceImplementation(store, new StubClientFactory(client), NullLogger<CustomerServiceImplementation>.Instance);
        var controller = new CustomersController(service);

        var result = await controller.DeleteCustomer(MockData.CustomerId, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.False(store.Customers.ContainsKey(MockData.CustomerId));
        Assert.True(content.Disposed);
    }

    private sealed class StubClientFactory(HttpClient client) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => client;
    }
}
