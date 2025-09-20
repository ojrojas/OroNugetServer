namespace OroNugetServer.Domain.Entities;

public class PackageVersion : IEquatable<PackageVersion>
{
    private readonly string major;
    private readonly string minor;
    private readonly string patch;

    public PackageVersion(string Major, string Minor, string Patch)
    {
        major = Major;
        minor = Minor;
        patch = Patch;
    }

    public PackageVersion Value => new(major, minor, patch);

    public bool Equals(PackageVersion? other)
    => other is not null && StringComparer.OrdinalIgnoreCase.Equals((major, minor, patch), other);
    public override bool Equals(object? other) => other is PackageVersion p && Equals((major, minor, patch));
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode((major, minor, patch));
}