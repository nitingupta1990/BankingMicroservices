using System.Net;
using AccountService.API.Services;
using Banking.Shared;
using Banking.Shared.Errors;

namespace Banking.Tests;

public class CustomerClientTests
{
    [Fact]
    public async Task GetCustomerOrThrowAsync_WhenSuccessful_DisposesResponseAndReturnsCustomer()
    {
        var content = new TrackingContent($"{{\"id\":\"{MockData.CustomerId}\",\"fullName\":\"Alex\",\"email\":\"alex@example.com\",\"phoneNumber\":\"123\"}}");
        var handler = new StubHandler(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://customerservice") };
        var client = new CustomerClient(httpClient);

        var customer = await client.GetCustomerOrThrowAsync(MockData.CustomerId);

        Assert.Equal(MockData.CustomerId, customer.Id);
        Assert.Equal("Alex", customer.FullName);
        Assert.Equal($"/api/customers/{MockData.CustomerId}", handler.Path);
        Assert.True(content.Disposed);
    }

    [Fact]
    public async Task GetCustomerOrThrowAsync_WhenMissing_DisposesResponseAndRejectsCustomer()
    {
        var content = new TrackingContent("");
        var handler = new StubHandler(() => new HttpResponseMessage(HttpStatusCode.NotFound) { Content = content });
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://customerservice") };
        var client = new CustomerClient(httpClient);

        var exception = await Assert.ThrowsAsync<InvalidRequestException>(() => client.GetCustomerOrThrowAsync(MockData.CustomerId));

        Assert.Contains(MockData.CustomerId.ToString(), exception.Message);
        Assert.True(content.Disposed);
    }
}
