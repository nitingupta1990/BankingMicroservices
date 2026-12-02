using Banking.Shared.DTOs;

namespace AccountService.API.Services;

public interface IAccountService
{
    Task<AccountDto> CreateAsync(CreateAccountDto request, CancellationToken cancellationToken = default);
    Task<AccountDto> AddMoneyAsync(Guid accountId, TransactionRequestDto request, CancellationToken cancellationToken = default);
    Task<AccountDto> WithdrawMoneyAsync(Guid accountId, TransactionRequestDto request, CancellationToken cancellationToken = default);
    Task<AccountDetailsResponseDto> GetDetailsAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task DeleteByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
}