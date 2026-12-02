using System.Net;
using System.Net.Http.Json;
using Banking.Shared.DTOs;
using Banking.Shared.Errors;

namespace AccountService.API.Services;

public class CustomerClient
{
    private readonly HttpClient _httpClient;

    public CustomerClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CustomerDto> GetCustomerOrThrowAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"/api/customers/{customerId}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new InvalidRequestException($"Invalid customer ID '{customerId}': customer does not exist.");
        }

        response.EnsureSuccessStatusCode();

        var customer = await response.Content.ReadFromJsonAsync<CustomerDto>(cancellationToken);
        return customer ?? throw new InvalidOperationException("Customer response payload was empty.");
    }
}