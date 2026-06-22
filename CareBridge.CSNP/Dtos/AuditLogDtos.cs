using System;
using System.Collections.Generic;

namespace CareBridge.CSNP.Dtos;

public record AuditLogDto(
    string LogId,
    string UserId,
    string Action,
    DateTime Timestamp,
    string? Rationale
);

public record GetAuditLogsResponse(
    List<AuditLogDto> Logs
);
