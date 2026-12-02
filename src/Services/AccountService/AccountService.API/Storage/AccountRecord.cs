namespace AccountService.API.Services;

public sealed record AccountRecord(
    Guid AccountId,
    Guid CustomerId,
    decimal Balance,
    DateTime CreatedAtUtc);
