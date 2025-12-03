using NotifySystem.Application.Cqs;
using NotifySystem.Core.Domain.Entities;
using NotifySystem.Core.Domain.Repositories.Specifications;
using NotifySystem.Core.Domain.SharedKernel.Result;
using NotifySystem.Core.Domain.SharedKernel.Specification;
using NotifySystem.Core.Domain.SharedKernel.Storage;

namespace NotifySystem.Application.Features.Recipients;

public class SearchRecipientQuery : Query<IReadOnlyList<Recipient>> 
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? DeviceToken { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? CreatedAfter { get; set; }
    public DateTime? CreatedBefore { get; set; }
    public bool? HasEmail { get; set; }
    public bool? HasPhone { get; set; }
    public bool? HasDeviceToken { get; set; }
    public string? SearchTerm { get; set; } 
}

public class SearchRecipientQueryHandler : QueryHandler<SearchRecipientQuery, IReadOnlyList<Recipient>>
{
    private readonly IReadonlyRepository<Recipient> _recipientRepository;
    
    public SearchRecipientQueryHandler(IReadonlyRepository<Recipient> recipientRepository)
    {
        _recipientRepository = recipientRepository;
    }
    public override async Task<Result<IReadOnlyList<Recipient>>> Handle(SearchRecipientQuery request, CancellationToken cancellationToken)
    {
        ISpecification<Recipient> recipientSpec = Specification<Recipient>.Empty();
        
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var searchSpec = RecipientSpecification.ByName(request.SearchTerm)
                .Or(RecipientSpecification.ByEmail(request.SearchTerm))
                .Or(RecipientSpecification.ByPhone(request.SearchTerm));
            
            recipientSpec = recipientSpec.And(searchSpec);
        }
        else
        {
            if (!string.IsNullOrEmpty(request.Name))
            {
                recipientSpec = recipientSpec.And(RecipientSpecification.ByName(request.Name));
            }

            if (!string.IsNullOrEmpty(request.Email))
            {
                recipientSpec = recipientSpec.And(RecipientSpecification.ByEmail(request.Email));
            }

            if (!string.IsNullOrEmpty(request.Phone))
            {
                recipientSpec = recipientSpec.And(RecipientSpecification.ByPhone(request.Phone));
            }

            if (!string.IsNullOrEmpty(request.DeviceToken))
            {
                recipientSpec = recipientSpec.And(RecipientSpecification.ByDeviceToken(request.DeviceToken));
            }
        }
        
        if (request.IsActive.HasValue)
        {
            recipientSpec = recipientSpec.And(request.IsActive.Value 
                ? RecipientSpecification.IsActive() 
                : RecipientSpecification.IsInactive());
        }

        if (request.CreatedAfter.HasValue)
        {
            recipientSpec = recipientSpec.And(RecipientSpecification.CreatedAfter(request.CreatedAfter.Value));
        }

        if (request.CreatedBefore.HasValue)
        {
            recipientSpec = recipientSpec.And(RecipientSpecification.CreatedBefore(request.CreatedBefore.Value));
        }
        
        if (request.HasEmail.HasValue && request.HasEmail.Value)
        {
            recipientSpec = recipientSpec.And(RecipientSpecification.HasEmail());
        }

        if (request.HasPhone.HasValue && request.HasPhone.Value)
        {
            recipientSpec = recipientSpec.And(RecipientSpecification.HasPhone());
        }

        if (request.HasDeviceToken.HasValue && request.HasDeviceToken.Value)
        {
            recipientSpec = recipientSpec.And(RecipientSpecification.HasDeviceToken());
        }

        var recipients = await _recipientRepository.ListAsync(recipientSpec, cancellationToken);

        return Success(recipients);
    }
}