using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBridge.CSNP.Models;

public enum ComplianceReportType
{
    WeeklyAudit,
    Annual,
    Other
}

public enum ComplianceReportStatus
{
    Ready,
    Processing,
    Failed
}

public class ComplianceReport
{
    [Key]
    [StringLength(20)]
    public string ReportId { get; set; } = string.Empty;

    [Required]
    public DateTime GeneratedAt { get; set; }

    [Required]
    [StringLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public ComplianceReportType Type { get; set; }

    [Required]
    [StringLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public ComplianceReportStatus Status { get; set; }

    [Required]
    [StringLength(255)]
    public string DownloadUrl { get; set; } = string.Empty;
}
