using System.ComponentModel.DataAnnotations;

namespace Banking.Shared.DTOs;

public record CustomerDto(
    Guid Id,
    string FullName,
    string Email,
    string PhoneNumber
);

public record CreateCustomerDto(
    [Required] string FullName,
    [Required] string Email,
    [Required] string PhoneNumber
);

public record UpdateCustomerDto(
    [Required] string FullName,
    [Required] string Email,
    [Required] string PhoneNumber
);