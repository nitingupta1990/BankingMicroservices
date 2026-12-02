using System.Net;
using System.Net.Http.Json;
using Banking.Shared;
using Banking.Shared.DTOs;
using CustomerService.API.Controllers;
using CustomerService.API.Services;
using CustomerService.API.Storage;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using CustomerServiceImplementation = CustomerService.API.Services.CustomerService;

namespace Banking.Tests;

public class CustomerValidationTests
{
    [Theory]
    [InlineData(" ", "email@example.com", "123")]
    [InlineData("Name", "\t", "123")]
    [InlineData("Name", "email@example.com", " ")]
    public async Task CreateAndUpdate_RejectWhitespaceFields(string name, string email, string phone)
    {
        using var server = CreateServer();
        using var client = server.CreateClient();

        using var create = await client.PostAsJsonAsync("/api/customers", new CreateCustomerDto(name, email, phone));
        using var update = await client.PutAsJsonAsync($"/api/customers/{MockData.CustomerId}", new UpdateCustomerDto(name, email, phone));

        Assert.Equal(HttpStatusCode.BadRequest, create.StatusCode);
        Assert.Equal("application/problem+json", create.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.BadRequest, update.StatusCode);
        Assert.Equal("application/problem+json", update.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task CreateAndUpdate_AcceptPopulatedFields()
    {
        using var server = CreateServer();
        using var client = server.CreateClient();

        using var create = await client.PostAsJsonAsync("/api/customers", new CreateCustomerDto("Name", "email@example.com", "123"));
        using var update = await client.PutAsJsonAsync($"/api/customers/{MockData.CustomerId}", new UpdateCustomerDto("Name", "email@example.com", "123"));

        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
    }

    private static TestServer CreateServer() => new(new WebHostBuilder()
        .ConfigureServices(services =>
        {
            services.AddControllers().AddApplicationPart(typeof(CustomersController).Assembly);
            services.AddSingleton<InMemoryCustomerStore>();
            services.AddHttpClient("AccountService", client => client.BaseAddress = new Uri("http://accountservice"));
            services.AddScoped<ICustomerService, CustomerServiceImplementation>();
        })
        .Configure(app =>
        {
            app.UseRouting();
            app.UseEndpoints(endpoints => endpoints.MapControllers());
        }));
}
