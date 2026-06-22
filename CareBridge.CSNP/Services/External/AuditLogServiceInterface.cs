namespace CareBridge.CSNP.Services.External;

public interface IExternalAuditLogService
{
    Task LogExternalAsync(string message);
}

public class ExternalAuditLogServiceStub : IExternalAuditLogService
{
    public Task LogExternalAsync(string message)
    {
        // Stub for external dependency
        return Task.CompletedTask;
    }
}
