using Vectra.Application.Contracts;

namespace Vectra.Application.UseCases;

public interface ICreateVector
{
    VectorDto Execute(CreateVectorRequest request);
}