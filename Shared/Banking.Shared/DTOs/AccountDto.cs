namespace Banking.Shared.DTOs;

public record AccountDto(
    Guid AccountId,
    Guid CustomerId,
    decimal Balance,
    DateTime CreatedAtUtc
);

public record CreateAccountDto(
    Guid CustomerId,
    decimal InitialDeposit = 0m
);

public record TransactionRequestDto(
    Guid CustomerId,
    decimal Amount
);

public record AccountDetailsResponseDto(
    Guid AccountId,
    decimal Balance,
    DateTime CreatedAtUtc,
    CustomerDto Customer
);