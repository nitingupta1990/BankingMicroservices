using AccountService.API.Storage;
using Banking.Shared.DTOs;
using Banking.Shared.Errors;

namespace AccountService.API.Services;

public class AccountService : IAccountService
{
    private readonly InMemoryAccountStore _store;
    private readonly CustomerClient _customerClient;

    public AccountService(InMemoryAccountStore store, CustomerClient customerClient)
    {
        _store = store;
        _customerClient = customerClient;
    }

    public async Task<AccountDto> CreateAsync(CreateAccountDto request, CancellationToken cancellationToken = default)
    {
        if (request.InitialDeposit < 0)
            throw new InvalidRequestException("Initial deposit cannot be negative.");

        await _customerClient.GetCustomerOrThrowAsync(request.CustomerId, cancellationToken);

        var account = new AccountRecord(
            Guid.NewGuid(),
            request.CustomerId,
            request.InitialDeposit,
            DateTime.UtcNow);

        lock (_store.SyncRoot)
        {
            if (!_store.Accounts.TryAdd(account.AccountId, account))
                throw new InvalidOperationException("A new account could not be added to the local mock store.");
        }

        return ToDto(account);
    }

    public async Task<AccountDto> AddMoneyAsync(
        Guid accountId,
        TransactionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
            throw new InvalidRequestException("Deposit amount must be greater than zero.");

        await _customerClient.GetCustomerOrThrowAsync(request.CustomerId, cancellationToken);

        lock (_store.SyncRoot)
        {
            if (!_store.Accounts.TryGetValue(accountId, out var account))
                throw new ResourceNotFoundException($"Account with ID '{accountId}' was not found.");

            if (account.CustomerId != request.CustomerId)
                throw new InvalidRequestException("Customer ID does not match the owner of this account.");

            var updated = account with { Balance = account.Balance + request.Amount };
            _store.Accounts[accountId] = updated;
            return ToDto(updated);
        }
    }

    public async Task<AccountDto> WithdrawMoneyAsync(
        Guid accountId,
        TransactionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
            throw new InvalidRequestException("Withdrawal amount must be greater than zero.");

        await _customerClient.GetCustomerOrThrowAsync(request.CustomerId, cancellationToken);

        lock (_store.SyncRoot)
        {
            if (!_store.Accounts.TryGetValue(accountId, out var account))
                throw new ResourceNotFoundException($"Account with ID '{accountId}' was not found.");

            if (account.CustomerId != request.CustomerId)
                throw new InvalidRequestException("Customer ID does not match the owner of this account.");

            if (account.Balance < request.Amount)
                throw new BusinessConflictException("Insufficient balance for withdrawal.");

            var updated = account with { Balance = account.Balance - request.Amount };
            _store.Accounts[accountId] = updated;
            return ToDto(updated);
        }
    }

    public async Task<AccountDetailsResponseDto> GetDetailsAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        AccountRecord account;
        lock (_store.SyncRoot)
        {
            if (!_store.Accounts.TryGetValue(accountId, out account!))
                throw new ResourceNotFoundException($"Account with ID '{accountId}' was not found.");
        }

        var customer = await _customerClient.GetCustomerOrThrowAsync(account.CustomerId, cancellationToken);

        return new AccountDetailsResponseDto(
            account.AccountId,
            account.Balance,
            account.CreatedAtUtc,
            customer
        );
    }

    public Task DeleteByIdAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            if (!_store.Accounts.Remove(accountId))
                throw new ResourceNotFoundException($"Account with ID '{accountId}' was not found.");
        }

        return Task.CompletedTask;
    }

    public Task DeleteByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            var accountIds = _store.Accounts.Values
                .Where(account => account.CustomerId == customerId)
                .Select(account => account.AccountId)
                .ToArray();

            foreach (var accountId in accountIds)
                _store.Accounts.Remove(accountId);
        }

        return Task.CompletedTask;
    }

    private static AccountDto ToDto(AccountRecord account) =>
        new(account.AccountId, account.CustomerId, account.Balance, account.CreatedAtUtc);
}
