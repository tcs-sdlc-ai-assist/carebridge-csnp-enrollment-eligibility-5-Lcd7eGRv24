using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CareBridge.CSNP.Dtos;

public record EvidenceDto(
    [property: Required]
    [property: StringLength(20)]
    string Type,

    [property: StringLength(50)]
    string? Code,

    [property: StringLength(100)]
    string? Value,

    [property: DataType(DataType.Date)]
    DateTime? Date
);

public record ValidateEligibilityRequest(
    [property: Required]
    [property: StringLength(20)]
    string ApplicationId,

    [property: Required]
    [property: StringLength(50)]
    string ConditionGroup,

    [property: Required]
    List<string> Icd10Codes,

    [property: Required]
    List<EvidenceDto> Evidence
);

public record ValidateEligibilityResponse(
    bool Eligible,
    List<string> MissingDocuments,
    string DecisionRationale
);
