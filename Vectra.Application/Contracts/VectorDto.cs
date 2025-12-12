using Vectra.Domain.Enums;

namespace Vectra.Application.Contracts;

public sealed record VectorDto(
    Guid Id,
    string Title,
    string? Description,
    VectorState State
);