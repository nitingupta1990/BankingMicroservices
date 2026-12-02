namespace Banking.Shared.Errors;

public sealed class InvalidRequestException(string message) : Exception(message);

public sealed class ResourceNotFoundException(string message) : Exception(message);

public sealed class BusinessConflictException(string message) : Exception(message);
