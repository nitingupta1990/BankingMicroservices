namespace CustomerService.API.Storage;

public sealed record CustomerRecord(
    Guid Id,
    string FullName,
    string Email,
    string PhoneNumber);
