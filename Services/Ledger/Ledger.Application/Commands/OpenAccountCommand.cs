using MediatR;
using Ledger.Domain.ValueObjects;

namespace Ledger.Application.Commands;

public record OpenAccountCommand(string OwnerId, decimal InitialAmount, string Currency) : IRequest<Guid>;