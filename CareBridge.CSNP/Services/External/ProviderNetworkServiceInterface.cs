namespace CareBridge.CSNP.Services.External;

public interface IProviderNetworkService
{
    Task<bool> ValidateProviderAsync(int providerId);
}

public class ProviderNetworkServiceStub : IProviderNetworkService
{
    public Task<bool> ValidateProviderAsync(int providerId)
    {
        // Stub for external dependency
        return Task.FromResult(true);
    }
}
