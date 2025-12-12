//using Vectra.Application.Abstractions;
//using Vectra.Domain.Entities;

//namespace Vectra.Application.UseCases.CreateVector;

//public sealed class CreateVectorCommand
//{
//    private readonly IVectorRepository _repository;

//    public CreateVectorCommand(IVectorRepository repository)
//    {
//        _repository = repository;
//    }

//    public async Task ExecuteAsync(string title, string? description, CancellationToken ct)
//    {
//        var vector = new Vector(Guid.NewGuid(), title, description);
//        await _repository.AddAsync(vector, ct);
//    }
//}