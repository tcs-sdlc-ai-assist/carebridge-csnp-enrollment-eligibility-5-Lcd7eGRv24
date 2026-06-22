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
public class ApplicationsController(IApplicationService applicationService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ApplicationResponseDto>>> GetAll()
    {
        var result = await applicationService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApplicationResponseDto>> GetById(int id)
    {
        var result = await applicationService.GetByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ApplicationResponseDto>> Create([FromBody] CreateApplicationRequestDto request)
    {
        var created = await applicationService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApplicationResponseDto>> Update(int id, [FromBody] UpdateApplicationRequestDto request)
    {
        var updated = await applicationService.UpdateAsync(id, request);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await applicationService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}

// Stub interfaces and DTOs for compilation
public interface IApplicationService
{
    Task<IEnumerable<ApplicationResponseDto>> GetAllAsync();
    Task<ApplicationResponseDto?> GetByIdAsync(int id);
    Task<ApplicationResponseDto> CreateAsync(CreateApplicationRequestDto request);
    Task<ApplicationResponseDto?> UpdateAsync(int id, UpdateApplicationRequestDto request);
    Task<bool> DeleteAsync(int id);
}

public record ApplicationResponseDto(int Id, string Name);
public record CreateApplicationRequestDto(string Name);
public record UpdateApplicationRequestDto(string Name);
