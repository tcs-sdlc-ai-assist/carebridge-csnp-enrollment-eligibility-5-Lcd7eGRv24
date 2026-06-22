using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBridge.CSNP.Models;

public class AuditLog
{
    [Key]
    [StringLength(20)]
    public string LogId { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Action { get; set; } = string.Empty;

    [Required]
    public DateTime Timestamp { get; set; }

    [StringLength(255)]
    public string? Rationale { get; set; }

    [StringLength(50)]
    public string? Source { get; set; }

    [StringLength(20)]
    public string? ResourceId { get; set; }

    [StringLength(20)]
    public string? ResourceType { get; set; }
}
