using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ledger.Application.Commands;
using Ledger.Application.Queries;

namespace Ledger.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AccountsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> OpenAccount([FromBody] OpenAccountCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetBalance), new { id }, null);
    }

    [HttpGet("{id}/balance")]
    public async Task<IActionResult> GetBalance(Guid id)
    {
        var balance = await _mediator.Send(new GetAccountBalanceQuery(id));
        return Ok(balance);
    }
}