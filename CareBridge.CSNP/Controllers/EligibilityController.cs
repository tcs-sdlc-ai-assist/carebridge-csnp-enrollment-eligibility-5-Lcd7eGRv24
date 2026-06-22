using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CareBridge.CSNP.Services;
using CareBridge.CSNP.Dtos;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CareBridge.CSNP.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class EligibilityController(IEligibilityService eligibilityService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EligibilityResponseDto>>> GetAll()
    {
        var result = await eligibilityService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EligibilityResponseDto>> GetById(int id)
    {
        var result = await eligibilityService.GetByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<EligibilityResponseDto>> Create([FromBody] CreateEligibilityRequestDto request)
    {
        var created = await eligibilityService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EligibilityResponseDto>> Update(int id, [FromBody] UpdateEligibilityRequestDto request)
    {
        var updated = await eligibilityService.UpdateAsync(id, request);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await eligibilityService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}

// Stub interfaces and DTOs for compilation
public interface IEligibilityService
{
    Task<IEnumerable<EligibilityResponseDto>> GetAllAsync();
    Task<EligibilityResponseDto?> GetByIdAsync(int id);
    Task<EligibilityResponseDto> CreateAsync(CreateEligibilityRequestDto request);
    Task<EligibilityResponseDto?> UpdateAsync(int id, UpdateEligibilityRequestDto request);
    Task<bool> DeleteAsync(int id);
}

public record EligibilityResponseDto(int Id, string Status);
public record CreateEligibilityRequestDto(string Status);
public record UpdateEligibilityRequestDto(string Status);
