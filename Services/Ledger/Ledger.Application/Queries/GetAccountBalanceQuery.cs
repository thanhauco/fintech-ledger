using MediatR;
using Ledger.Domain.ValueObjects;

public record GetAccountBalanceQuery(Guid AccountId) : IRequest<Money>;