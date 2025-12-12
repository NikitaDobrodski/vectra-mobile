namespace Vectra.Application.Contracts;

public sealed record CreateVectorRequest(
    string Title,
    string? Description
);