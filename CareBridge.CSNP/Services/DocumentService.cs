using CareBridge.CSNP.Dtos;
using System;
using Microsoft.Extensions.Logging;

namespace CareBridge.CSNP.Services;

public interface IDocumentService
{
    Task<DocumentResponse> UploadDocumentAsync(DocumentUploadRequest request);
    Task<DocumentResponse?> GetDocumentAsync(int documentId);
}

public class DocumentService(ILogger<DocumentService> logger) : IDocumentService
{
    public Task<DocumentResponse> UploadDocumentAsync(DocumentUploadRequest request)
    {
        // Stub: Return a dummy document
        logger.LogInformation("Document uploaded: {FileName}", request.FileName);
        return Task.FromResult(new DocumentResponse(1, request.FileName, DateTime.UtcNow));
    }

    public Task<DocumentResponse?> GetDocumentAsync(int documentId)
    {
        // Stub: Return null
        logger.LogInformation("GetDocument called for DocumentId={DocumentId}", documentId);
        return Task.FromResult<DocumentResponse?>(null);
    }
}
