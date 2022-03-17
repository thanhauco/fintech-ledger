using MediatR;
using Ledger.Infrastructure.Repositories;

public class GetAccountBalanceHandler : IRequestHandler<GetAccountBalanceQuery, Money>
{
    private readonly IAccountReadRepository _repository;

    public GetAccountBalanceHandler(IAccountReadRepository repository)
    {
        _repository = repository;
    }

    public async Task<Money> Handle(GetAccountBalanceQuery request, CancellationToken cancellationToken)
    {
        var account = await _repository.GetByIdAsync(request.AccountId);
        return new Money(account.Balance, account.Currency);
    }
}