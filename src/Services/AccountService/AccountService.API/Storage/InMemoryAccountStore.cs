using AccountService.API.Services;
using Banking.Shared;

namespace AccountService.API.Storage;

public sealed class InMemoryAccountStore
{
    public object SyncRoot { get; } = new();

    public Dictionary<Guid, AccountRecord> Accounts { get; } = new()
    {
        [MockData.AccountId] = new AccountRecord(
            MockData.AccountId,
            MockData.CustomerId,
            1500m,
            new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc))
    };
}
