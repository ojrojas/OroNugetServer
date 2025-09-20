namespace OroNugetServer.Domain.Abstracts;

public abstract class EntityBase
{
    public Guid Id { get; set; }
    DateTimeOffset LastUpdated { get; }
    DateTimeOffset Created { get; }
}
