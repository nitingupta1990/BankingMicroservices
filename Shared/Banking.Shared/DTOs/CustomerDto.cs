namespace Banking.Shared.DTOs;

public record CustomerDto(
    Guid Id,
    string FullName,
    string Email,
    string PhoneNumber
);

public record CreateCustomerDto(
    string FullName,
    string Email,
    string PhoneNumber
);

public record UpdateCustomerDto(
    string FullName,
    string Email,
    string PhoneNumber
);