using ERP.Domain.Entities.Finance;
using ERP.Domain.Interfaces;
using MediatR;

namespace ERP.Application.Features.Finance.Accounts.Handlers;

public class CreateAccountHandler : IRequestHandler<CreateAccountCommand, Guid>
{
    private readonly IAccountRepository _repository;

    public CreateAccountHandler(IAccountRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            Code = request.Code,
            Name = request.Name,
            AccountType = request.AccountType,
            ParentAccountId = request.ParentAccountId,
            Description = request.Description,
            Currency = request.Currency,
            AllowManualEntry = request.AllowManualEntry,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(account, cancellationToken);
        return account.Id;
    }
}

public class UpdateAccountHandler : IRequestHandler<UpdateAccountCommand, Unit>
{
    private readonly IAccountRepository _repository;

    public UpdateAccountHandler(IAccountRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (account == null) throw new KeyNotFoundException($"Account {request.Id} not found");

        account.Name = request.Name;
        account.Description = request.Description;
        account.ParentAccountId = request.ParentAccountId;
        account.AllowManualEntry = request.AllowManualEntry;
        account.LastModifiedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(account, cancellationToken);
        return Unit.Value;
    }
}

public class DeleteAccountHandler : IRequestHandler<DeleteAccountCommand, Unit>
{
    private readonly IAccountRepository _repository;

    public DeleteAccountHandler(IAccountRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (account == null) throw new KeyNotFoundException($"Account {request.Id} not found");

        await _repository.DeleteAsync(account, cancellationToken);
        return Unit.Value;
    }
}
