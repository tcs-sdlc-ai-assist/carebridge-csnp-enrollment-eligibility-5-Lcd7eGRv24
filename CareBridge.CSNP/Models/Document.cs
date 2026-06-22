using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBridge.CSNP.Models;

public enum DocumentType
{
    Attestation,
    Lab,
    Other
}

public class Document
{
    [Key]
    [StringLength(20)]
    public string DocumentId { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ApplicationId { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public DocumentType Type { get; set; }

    [Required]
    [StringLength(255)]
    public string Url { get; set; } = string.Empty;

    [Required]
    public DateTime UploadedAt { get; set; }

    [Required]
    [StringLength(20)]
    public string UploadedBy { get; set; } = string.Empty;

    [ForeignKey(nameof(ApplicationId))]
    public virtual Application Application { get; set; } = null!;
}
