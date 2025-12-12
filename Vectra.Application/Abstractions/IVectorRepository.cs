using System.Numerics;
using Vectra.Domain.Entities;

namespace Vectra.Application.Abstractions;

public interface IVectorRepository
{
    Task<IReadOnlyList<Vector>> GetAllAsync(CancellationToken ct);
    Task AddAsync(Vector vector, CancellationToken ct);
}