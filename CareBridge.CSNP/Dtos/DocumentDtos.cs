using System;
using System.ComponentModel.DataAnnotations;

namespace CareBridge.CSNP.Dtos;

public record DocumentUploadRequest(
    [property: Required]
    [property: StringLength(255)]
    string FileName,

    [property: Required]
    byte[] Content
);

public record DocumentResponse(
    int DocumentId,
    string FileName,
    DateTime UploadedAt
);
