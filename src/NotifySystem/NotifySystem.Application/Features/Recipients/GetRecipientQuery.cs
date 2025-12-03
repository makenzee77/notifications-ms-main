using Microsoft.IdentityModel.Tokens.Experimental;
using NotifySystem.Application.Cqs;
using NotifySystem.Core.Domain.Entities;
using NotifySystem.Core.Domain.Repositories;
using NotifySystem.Core.Domain.SharedKernel.Result;
using NotifySystem.Core.Domain.SharedKernel.Storage;
using ValidationError = NotifySystem.Core.Domain.SharedKernel.Result.ValidationError;

namespace NotifySystem.Application.Features.Recipients;

public class GetRecipientQuery : Query<Recipient> 
{
    public long Id { get; set; }   
}

public class GetRecipientQueryHandler : QueryHandler<GetRecipientQuery, Recipient>
{
    private readonly IReadonlyRepository<Recipient> _recipientRepository;
    public GetRecipientQueryHandler(IReadonlyRepository<Recipient> recipientRepository)
    {
        _recipientRepository = recipientRepository;
    }
    public override async Task<Result<Recipient>> Handle(GetRecipientQuery request, CancellationToken cancellationToken)
    {
        var recipient = await _recipientRepository.FindAsync([request.Id], cancellationToken);

        if (recipient == null)
        {
            return Result<Recipient>.Error(ValidationError.Create("Recipient not found"));
        }
        return Success(recipient);
    }

}