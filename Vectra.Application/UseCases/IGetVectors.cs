using Vectra.Application.Contracts;

namespace Vectra.Application.UseCases;

public interface IGetVectors
{
    IReadOnlyList<VectorDto> Execute();
}