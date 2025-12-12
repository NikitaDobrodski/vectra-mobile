//using Vectra.Application.Abstractions;
//using Vectra.Domain.Entities;

//namespace Vectra.Application.UseCases.GetVectors;

//public sealed class GetVectorsQuery
//{
//    private readonly IVectorRepository _repository;

//    public GetVectorsQuery(IVectorRepository repository)
//    {
//        _repository = repository;
//    }

//    public Task<IReadOnlyList<Vector>> ExecuteAsync(CancellationToken ct)
//        => _repository.GetAllAsync(ct);
//}