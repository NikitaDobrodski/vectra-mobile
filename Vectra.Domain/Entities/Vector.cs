using Vectra.Domain.Enums;

namespace Vectra.Domain.Entities;

public sealed class Vector
{
    public Guid Id { get; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public VectorState State { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }

    public Vector(Guid id, string title, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(
                "Заголовок вектора не может быть пустым.",
                nameof(title));

        Id = id;
        Title = title;
        Description = description;
        State = VectorState.Planned;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(
                "Заголовок вектора не может быть пустым.",
                nameof(title));

        Title = title;
        Description = description;
        Touch();
    }

    public void Activate()
    {
        EnsureNotArchived();
        State = VectorState.Active;
        Touch();
    }

    public void Complete()
    {
        EnsureNotArchived();
        State = VectorState.Completed;
        Touch();
    }

    public void Archive()
    {
        State = VectorState.Archived;
        Touch();
    }

    private void EnsureNotArchived()
    {
        if (State == VectorState.Archived)
            throw new InvalidOperationException(
                "Архивированный вектор нельзя изменять.");
    }

    private void Touch()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}