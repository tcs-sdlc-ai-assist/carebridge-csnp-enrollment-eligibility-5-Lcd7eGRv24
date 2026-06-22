using CareBridge.CSNP.Dtos;
using Microsoft.Extensions.Logging;

namespace CareBridge.CSNP.Services;

public interface IEligibilityService
{
    Task<bool> CheckEligibilityAsync(CreateApplicationRequest request);
}

public class EligibilityService(ILogger<EligibilityService> logger) : IEligibilityService
{
    public Task<bool> CheckEligibilityAsync(CreateApplicationRequest request)
    {
        // Stub: Always eligible for MVP
        logger.LogInformation("Eligibility checked for product {Product}", request.Product);
        return Task.FromResult(true);
    }
}
