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
public class AuditLogsController(IAuditLogService auditLogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuditLogResponseDto>>> GetAll()
    {
        var result = await auditLogService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuditLogResponseDto>> GetById(int id)
    {
        var result = await auditLogService.GetByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }
}

// Stub interfaces and DTOs for compilation
public interface IAuditLogService
{
    Task<IEnumerable<AuditLogResponseDto>> GetAllAsync();
    Task<AuditLogResponseDto?> GetByIdAsync(int id);
}

public record AuditLogResponseDto(int Id, string Action, string User, string Timestamp);
