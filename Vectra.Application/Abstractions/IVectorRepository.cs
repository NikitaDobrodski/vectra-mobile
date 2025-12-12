using Vectra.Domain.Entities;

namespace Vectra.Application.Abstractions;

public interface IVectorRepository
{
    void Add(Vector vector);
    IReadOnlyList<Vector> GetAll();
    void SaveChanges();
}