using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CareBridge.CSNP.Dtos;

public record DocumentDto(
    [property: Required]
    [property: StringLength(20)]
    string Type,

    [property: Required]
    [property: StringLength(255)]
    string Url
);

public record CreateApplicationRequest(
    [property: Required]
    [property: StringLength(20)]
    string MemberId,

    [property: Required]
    [property: StringLength(20)]
    string SourceChannel,

    [property: Required]
    [property: StringLength(50)]
    string Product,

    [property: Required]
    [property: DataType(DataType.Date)]
    DateTime EffectiveDate,

    [property: Required]
    List<DocumentDto> Documents,

    [property: StringLength(20)]
    string? BrokerReference,

    [property: StringLength(20)]
    string? ProviderReference
);

public record CreateApplicationResponse(
    string ApplicationId,
    string Status,
    DateTime CreatedAt
);

public record GetApplicationResponse(
    string ApplicationId,
    string MemberId,
    string SourceChannel,
    string Product,
    DateTime EffectiveDate,
    string Status,
    List<DocumentDto> Documents,
    string? BrokerReference,
    string? ProviderReference,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record UpdateApplicationRequest(
    [property: Required]
    [property: StringLength(20)]
    string ApplicationId,

    [property: Required]
    [property: StringLength(50)]
    string Product,

    [property: Required]
    [property: DataType(DataType.Date)]
    DateTime EffectiveDate,

    [property: Required]
    List<DocumentDto> Documents,

    [property: StringLength(20)]
    string? BrokerReference,

    [property: StringLength(20)]
    string? ProviderReference
);

public record UpdateApplicationResponse(
    string ApplicationId,
    string Status,
    DateTime UpdatedAt
);
