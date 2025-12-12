namespace Vectra.Application.FSharp.UseCases

open System
open Vectra.Domain.Entities
open Vectra.Application.Abstractions
open Vectra.Application.Contracts

type CreateVector(repository: IVectorRepository) =

    member _.Execute(request: CreateVectorRequest) : VectorDto =
        let vector =
            Vector(
                Guid.NewGuid(),
                request.Title,
                request.Description
            )

        repository.Add(vector)
        repository.SaveChanges()

        VectorDto(
            vector.Id,
            vector.Title,
            vector.Description,
            vector.State
        )
