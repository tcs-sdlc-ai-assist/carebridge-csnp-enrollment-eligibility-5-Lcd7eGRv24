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
public class ComplianceReportsController(IComplianceReportService complianceReportService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ComplianceReportResponseDto>>> GetAll()
    {
        var result = await complianceReportService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ComplianceReportResponseDto>> GetById(int id)
    {
        var result = await complianceReportService.GetByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ComplianceReportResponseDto>> Create([FromBody] CreateComplianceReportRequestDto request)
    {
        var created = await complianceReportService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}

// Stub interfaces and DTOs for compilation
public interface IComplianceReportService
{
    Task<IEnumerable<ComplianceReportResponseDto>> GetAllAsync();
    Task<ComplianceReportResponseDto?> GetByIdAsync(int id);
    Task<ComplianceReportResponseDto> CreateAsync(CreateComplianceReportRequestDto request);
}

public record ComplianceReportResponseDto(int Id, string Title);
public record CreateComplianceReportRequestDto(string Title);
