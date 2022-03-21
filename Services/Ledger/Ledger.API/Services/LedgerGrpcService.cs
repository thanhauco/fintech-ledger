using Grpc.Core;
using Ledger.API.Protos;
using MediatR;

public class LedgerGrpcService : LedgerService.LedgerServiceBase
{
    private readonly IMediator _mediator;

    public LedgerGrpcService(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override async Task<BalanceResponse> GetBalance(BalanceRequest request, ServerCallContext context)
    {
        var balance = await _mediator.Send(new GetAccountBalanceQuery(Guid.Parse(request.AccountId)));
        return new BalanceResponse { Amount = (double)balance.Amount, Currency = balance.Currency };
    }
}