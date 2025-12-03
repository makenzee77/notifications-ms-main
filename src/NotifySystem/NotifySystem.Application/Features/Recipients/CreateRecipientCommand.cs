using NotifySystem.Application.Cqs;
using NotifySystem.Core.Domain.Entities;
using NotifySystem.Core.Domain.Repositories;
using NotifySystem.Core.Domain.SharedKernel.Result;
using NotifySystem.Core.Domain.ValueObjects;

namespace NotifySystem.Application.Features.Recipients;

public class CreateRecipientCommand : Command
{
    public string Name { get; set; }
    public ContactInfo ContactInfo { get; set; }
    public bool IsValid() => !string.IsNullOrWhiteSpace(Name)
                             && ContactInfo.HasAnyContact();
}

public class CreateRecipientCommandHandler : CommandHandler<CreateRecipientCommand>
{
    private readonly IRecipientRepository _recipientRepository;

    public CreateRecipientCommandHandler(IRecipientRepository recipientRepository)
    {
        _recipientRepository = recipientRepository;
    }
    public override async Task<Result> Handle(CreateRecipientCommand request, CancellationToken cancellationToken)
    {
        if (!request.IsValid())
            return Error(new ValidationError("Recipient must have a least one contact"));
        
        var recipient = new Recipient(request.Name, request.ContactInfo);
        
        await _recipientRepository.AddAsync(recipient, cancellationToken);
        await _recipientRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
        
        return Success();
    }
}