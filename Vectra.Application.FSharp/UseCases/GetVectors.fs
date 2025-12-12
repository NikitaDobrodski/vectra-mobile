namespace Vectra.Application.FSharp.UseCases

open System.Collections.Generic
open Vectra.Domain.Entities
open Vectra.Application.Abstractions
open Vectra.Application.Contracts

type GetVectors(repository: IVectorRepository) =

    member _.Execute() : IReadOnlyList<VectorDto> =
        let vectors : IReadOnlyList<Vector> = repository.GetAll()

        vectors
        |> Seq.map (fun (v: Vector) ->
            VectorDto(
                v.Id,
                v.Title,
                v.Description,
                v.State
            ))
        |> Seq.toList
        :> IReadOnlyList<VectorDto>
