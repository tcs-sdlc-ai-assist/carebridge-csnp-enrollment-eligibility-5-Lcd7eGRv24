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
public class ExceptionsController(IExceptionService exceptionService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExceptionResponseDto>>> GetAll()
    {
        var result = await exceptionService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExceptionResponseDto>> GetById(int id)
    {
        var result = await exceptionService.GetByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ExceptionResponseDto>> Create([FromBody] CreateExceptionRequestDto request)
    {
        var created = await exceptionService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExceptionResponseDto>> Update(int id, [FromBody] UpdateExceptionRequestDto request)
    {
        var updated = await exceptionService.UpdateAsync(id, request);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await exceptionService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}

// Stub interfaces and DTOs for compilation
public interface IExceptionService
{
    Task<IEnumerable<ExceptionResponseDto>> GetAllAsync();
    Task<ExceptionResponseDto?> GetByIdAsync(int id);
    Task<ExceptionResponseDto> CreateAsync(CreateExceptionRequestDto request);
    Task<ExceptionResponseDto?> UpdateAsync(int id, UpdateExceptionRequestDto request);
    Task<bool> DeleteAsync(int id);
}

public record ExceptionResponseDto(int Id, string Description);
public record CreateExceptionRequestDto(string Description);
public record UpdateExceptionRequestDto(string Description);
