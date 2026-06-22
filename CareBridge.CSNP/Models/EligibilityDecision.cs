using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBridge.CSNP.Models;

public class EligibilityDecision
{
    [Key]
    [StringLength(20)]
    public string DecisionId { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ApplicationId { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string ConditionGroup { get; set; } = string.Empty;

    [Required]
    public bool Eligible { get; set; }

    [Required]
    [StringLength(255)]
    public string DecisionRationale { get; set; } = string.Empty;

    [Required]
    public DateTime DecidedAt { get; set; }

    [Required]
    [StringLength(20)]
    public string DecidedBy { get; set; } = string.Empty;

    [ForeignKey(nameof(ApplicationId))]
    public virtual Application Application { get; set; } = null!;
}
