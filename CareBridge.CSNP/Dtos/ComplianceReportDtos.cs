using System;

namespace CareBridge.CSNP.Dtos;

public record ComplianceReportDto(
    string ReportId,
    DateTime GeneratedAt,
    string Type,
    string Status,
    string DownloadUrl
);

public record GetComplianceReportResponse(
    ComplianceReportDto Report
);
