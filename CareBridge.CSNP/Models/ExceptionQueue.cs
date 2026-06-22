using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBridge.CSNP.Models;

public enum ExceptionStatus
{
    Open,
    Remediated,
    Closed
}

public class ExceptionQueue
{
    [Key]
    [StringLength(20)]
    public string ExceptionId { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ApplicationId { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Reason { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Ownership { get; set; } = string.Empty;

    [Required]
    public DateTime SLA { get; set; }

    [Required]
    [StringLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public ExceptionStatus Status { get; set; }

    [StringLength(100)]
    public string? RemediationAction { get; set; }

    public DateTime? CompletedAt { get; set; }

    [ForeignKey(nameof(ApplicationId))]
    public virtual Application Application { get; set; } = null!;
}
