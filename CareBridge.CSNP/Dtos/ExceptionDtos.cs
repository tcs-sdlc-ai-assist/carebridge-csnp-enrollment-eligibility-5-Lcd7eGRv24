using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CareBridge.CSNP.Dtos;

public record ExceptionQueueItemDto(
    string ExceptionId,
    string ApplicationId,
    string Reason,
    string Ownership,
    DateTime SLA,
    string Status,
    string? RemediationAction,
    DateTime? CompletedAt
);

public record RemediateExceptionRequest(
    [property: Required]
    [property: StringLength(20)]
    string ExceptionId,

    [property: Required]
    [property: StringLength(100)]
    string RemediationAction,

    [property: Required]
    List<DocumentDto> Documents
);

public record RemediateExceptionResponse(
    string ExceptionId,
    string Status,
    DateTime CompletedAt
);

public record ErrorResponse(
    int Status,
    string ErrorCode,
    string Message
);
