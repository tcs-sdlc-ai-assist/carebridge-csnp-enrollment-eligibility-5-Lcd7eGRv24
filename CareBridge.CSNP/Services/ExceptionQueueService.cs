using CareBridge.CSNP.Dtos;
using Microsoft.Extensions.Logging;

namespace CareBridge.CSNP.Services;

public interface IExceptionQueueService
{
    Task AddToExceptionQueueAsync(CreateApplicationRequest request, string reason);
}

public class ExceptionQueueService(ILogger<ExceptionQueueService> logger) : IExceptionQueueService
{
    public Task AddToExceptionQueueAsync(CreateApplicationRequest request, string reason)
    {
        // Log the exception with Product as identifier (no Name property in request)
        logger.LogWarning("Application for {Product} added to exception queue: {Reason}", request.Product, reason);
        return Task.CompletedTask;
    }
}
