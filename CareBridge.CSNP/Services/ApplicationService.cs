using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using CareBridge.CSNP.Models;
using CareBridge.CSNP.Data;
using CareBridge.CSNP.Dtos;
using CareBridge.CSNP.Services.External;

namespace CareBridge.CSNP.Services;

public interface IApplicationService
{
    Task<GetApplicationResponse?> GetApplicationByIdAsync(string applicationId);
    Task<IEnumerable<GetApplicationResponse>> GetAllApplicationsAsync();
    Task<CreateApplicationResponse> CreateApplicationAsync(CreateApplicationRequest request);
    Task<UpdateApplicationResponse?> UpdateApplicationAsync(string applicationId, UpdateApplicationRequest request);
    Task<bool> DeleteApplicationAsync(string applicationId);
}

public class ApplicationService(
    AppDbContext db,
    ILogger<ApplicationService> logger,
    IEligibilityService eligibilityService,
    IExceptionQueueService exceptionQueueService,
    IDocumentService documentService,
    IAuditLogService auditLogService,
    IProviderNetworkService providerNetworkService
) : IApplicationService
{
    public async Task<GetApplicationResponse?> GetApplicationByIdAsync(string applicationId)
    {
        var entity = await db.Applications
            .Include(a => a.Documents)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.ApplicationId == applicationId);
        if (entity == null) return null;
        return MapToGetApplicationResponse(entity);
    }

    public async Task<IEnumerable<GetApplicationResponse>> GetAllApplicationsAsync()
    {
        var entities = await db.Applications
            .Include(a => a.Documents)
            .AsNoTracking()
            .ToListAsync();
        return entities.Select(MapToGetApplicationResponse);
    }

    public async Task<CreateApplicationResponse> CreateApplicationAsync(CreateApplicationRequest request)
    {
        // Example: eligibility check
        var eligible = await eligibilityService.CheckEligibilityAsync(request);
        if (!eligible)
        {
            await exceptionQueueService.AddToExceptionQueueAsync(request, "Eligibility failed");
            throw new InvalidOperationException("Application is not eligible.");
        }
        var entity = new Application
        {
            ApplicationId = Guid.NewGuid().ToString(),
            MemberId = request.MemberId,
            SourceChannel = Enum.TryParse<SourceChannel>(request.SourceChannel, out var sc) ? sc : SourceChannel.Direct,
            Product = request.Product,
            EffectiveDate = request.EffectiveDate,
            Status = ApplicationStatus.Pending,
            BrokerReference = request.BrokerReference,
            ProviderReference = request.ProviderReference,
            CreatedAt = DateTime.UtcNow,
            Documents = request.Documents.Select(d => new Document
            {
                Type = Enum.Parse<DocumentType>(d.Type, true),
                Url = d.Url
            }).ToList()
        };
        db.Applications.Add(entity);
        await db.SaveChangesAsync();
        await auditLogService.LogAsync($"Application created: {entity.ApplicationId}");
        return new CreateApplicationResponse(entity.ApplicationId, entity.Status.ToString(), entity.CreatedAt);
    }

    public async Task<UpdateApplicationResponse?> UpdateApplicationAsync(string applicationId, UpdateApplicationRequest request)
    {
        var entity = await db.Applications.Include(a => a.Documents).FirstOrDefaultAsync(a => a.ApplicationId == applicationId);
        if (entity == null) return null;
        entity.Product = request.Product;
        entity.EffectiveDate = request.EffectiveDate;
        entity.BrokerReference = request.BrokerReference;
        entity.ProviderReference = request.ProviderReference;
        entity.UpdatedAt = DateTime.UtcNow;
        // Update documents
        entity.Documents.Clear();
        entity.Documents = request.Documents.Select(d => new Document
        {
            Type = Enum.Parse<DocumentType>(d.Type, true),
            Url = d.Url
        }).ToList();
        await db.SaveChangesAsync();
        await auditLogService.LogAsync($"Application updated: {entity.ApplicationId}");
        return new UpdateApplicationResponse(entity.ApplicationId, entity.Status.ToString(), entity.UpdatedAt ?? DateTime.UtcNow);
    }

    public async Task<bool> DeleteApplicationAsync(string applicationId)
    {
        var entity = await db.Applications.FirstOrDefaultAsync(a => a.ApplicationId == applicationId);
        if (entity == null) return false;
        db.Applications.Remove(entity);
        await db.SaveChangesAsync();
        await auditLogService.LogAsync($"Application deleted: {applicationId}");
        return true;
    }

    private static GetApplicationResponse MapToGetApplicationResponse(Application entity)
    {
        return new GetApplicationResponse(
            entity.ApplicationId,
            entity.MemberId,
            entity.SourceChannel.ToString(),
            entity.Product,
            entity.EffectiveDate,
            entity.Status.ToString(),
            entity.Documents?.Select(d => new DocumentDto(d.Type.ToString(), d.Url)).ToList() ?? new List<DocumentDto>(),
            entity.BrokerReference,
            entity.ProviderReference,
            entity.CreatedAt,
            entity.UpdatedAt
        );
    }
}
