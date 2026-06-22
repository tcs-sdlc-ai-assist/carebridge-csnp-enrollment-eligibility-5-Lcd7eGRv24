using Microsoft.Extensions.Logging;

namespace CareBridge.CSNP.Services;

public interface IAuditLogService
{
    Task LogAsync(string message);
}

public class AuditLogService(ILogger<AuditLogService> logger) : IAuditLogService
{
    public Task LogAsync(string message)
    {
        logger.LogInformation("AuditLog: {Message}", message);
        return Task.CompletedTask;
    }
}
