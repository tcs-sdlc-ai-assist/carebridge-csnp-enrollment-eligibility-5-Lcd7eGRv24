using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBridge.CSNP.Models;

public enum ApplicationStatus
{
    Pending,
    Approved,
    Rejected,
    Remediated
}

public enum SourceChannel
{
    Broker,
    Direct,
    Internal
}

public class Application
{
    [Key]
    [StringLength(20)]
    public string ApplicationId { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string MemberId { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public SourceChannel SourceChannel { get; set; }

    [Required]
    [StringLength(50)]
    public string Product { get; set; } = string.Empty;

    [Required]
    public DateTime EffectiveDate { get; set; }

    [Required]
    [StringLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public ApplicationStatus Status { get; set; }

    [StringLength(20)]
    public string? BrokerReference { get; set; }

    [StringLength(20)]
    public string? ProviderReference { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    public virtual ICollection<EligibilityDecision> EligibilityDecisions { get; set; } = new List<EligibilityDecision>();
    public virtual ICollection<ExceptionQueue> ExceptionQueues { get; set; } = new List<ExceptionQueue>();
}
