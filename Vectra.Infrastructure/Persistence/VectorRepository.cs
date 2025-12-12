using Microsoft.EntityFrameworkCore;
using Vectra.Application.Abstractions;
using Vectra.Domain.Entities;

namespace Vectra.Infrastructure.Persistence;

public sealed class VectorRepository : IVectorRepository
{
    private readonly AppDbContext _dbContext;

    public VectorRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(Vector vector)
    {
        _dbContext.Vectors.Add(vector);
    }

    public IReadOnlyList<Vector> GetAll()
    {
        return _dbContext.Vectors
            .AsNoTracking()
            .OrderByDescending(v => v.CreatedAt)
            .ToList();
    }

    public void SaveChanges()
    {
        _dbContext.SaveChanges();
    }
}