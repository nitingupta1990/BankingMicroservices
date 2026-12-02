using System.Net;
using Banking.Shared.DTOs;
using CustomerService.API.Storage;

namespace CustomerService.API.Services;

public class CustomerService : ICustomerService
{
    private readonly InMemoryCustomerStore _store;
    private readonly HttpClient _accountHttpClient;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(
        InMemoryCustomerStore store,
        IHttpClientFactory httpClientFactory,
        ILogger<CustomerService> logger)
    {
        _store = store;
        _accountHttpClient = httpClientFactory.CreateClient("AccountService");
        _logger = logger;
    }

    public Task<CustomerDto> CreateAsync(CreateCustomerDto request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var customer = new CustomerRecord(
            Guid.NewGuid(),
            request.FullName.Trim(),
            request.Email.Trim(),
            request.PhoneNumber.Trim());

        if (!_store.Customers.TryAdd(customer.Id, customer))
            throw new InvalidOperationException("A new customer could not be added to the local mock store.");

        return Task.FromResult(ToDto(customer));
    }

    public Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<CustomerDto> customers = _store.Customers.Values.Select(ToDto).ToArray();
        return Task.FromResult(customers);
    }

    public Task<CustomerDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_store.Customers.TryGetValue(id, out var customer))
            throw new KeyNotFoundException($"Customer with ID '{id}' was not found.");

        return Task.FromResult(ToDto(customer));
    }

    public Task<CustomerDto> UpdateAsync(Guid id, UpdateCustomerDto request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        while (true)
        {
            if (!_store.Customers.TryGetValue(id, out var customer))
                throw new KeyNotFoundException($"Customer with ID '{id}' was not found.");

            var updated = customer with
            {
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                PhoneNumber = request.PhoneNumber.Trim()
            };

            if (_store.Customers.TryUpdate(id, updated, customer))
                return Task.FromResult(ToDto(updated));
        }
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!_store.Customers.ContainsKey(id))
            throw new KeyNotFoundException($"Customer with ID '{id}' was not found.");

        var response = await _accountHttpClient.DeleteAsync($"/api/accounts/by-customer/{id}", cancellationToken);
        if (response.StatusCode != HttpStatusCode.NotFound)
        {
            response.EnsureSuccessStatusCode();
        }

        if (!_store.Customers.TryRemove(id, out _))
            throw new KeyNotFoundException($"Customer with ID '{id}' was not found.");

        _logger.LogInformation("Deleted customer {CustomerId} and triggered account cleanup.", id);
    }

    private static CustomerDto ToDto(CustomerRecord customer) =>
        new(customer.Id, customer.FullName, customer.Email, customer.PhoneNumber);
}
