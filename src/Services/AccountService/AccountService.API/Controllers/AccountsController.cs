using AccountService.API.Services;
using Banking.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AccountService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountsController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<AccountDto>> CreateAccount(
        [FromBody] CreateAccountDto request,
        CancellationToken cancellationToken)
    {
        var account = await _accountService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAccountDetails), new { accountId = account.AccountId }, account);
    }

    [HttpPost("{accountId:guid}/deposit")]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<AccountDto>> AddMoney(
        Guid accountId,
        [FromBody] TransactionRequestDto request,
        CancellationToken cancellationToken)
    {
        var updated = await _accountService.AddMoneyAsync(accountId, request, cancellationToken);
        return Ok(updated);
    }

    [HttpPost("{accountId:guid}/withdraw")]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<AccountDto>> WithdrawMoney(
        Guid accountId,
        [FromBody] TransactionRequestDto request,
        CancellationToken cancellationToken)
    {
        var updated = await _accountService.WithdrawMoneyAsync(accountId, request, cancellationToken);
        return Ok(updated);
    }

    [HttpGet("{accountId:guid}")]
    [ProducesResponseType(typeof(AccountDetailsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<AccountDetailsResponseDto>> GetAccountDetails(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        var details = await _accountService.GetDetailsAsync(accountId, cancellationToken);
        return Ok(details);
    }

    [HttpDelete("{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAccount(Guid accountId, CancellationToken cancellationToken)
    {
        await _accountService.DeleteByIdAsync(accountId, cancellationToken);
        return NoContent();
    }

    [HttpDelete("by-customer/{customerId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAccountsByCustomer(Guid customerId, CancellationToken cancellationToken)
    {
        await _accountService.DeleteByCustomerIdAsync(customerId, cancellationToken);
        return NoContent();
    }
}