namespace OroNugetServer.Persistence.Specifications;

public sealed class PackageSpecification : Specification<Package>
{
    public PackageSpecification(string name)
    {
        name = (name ?? string.Empty).Trim();
    }
    public Expression<Func<Package, bool>> Specify => throw new NotImplementedException();
}