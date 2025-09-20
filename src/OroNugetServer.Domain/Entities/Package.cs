namespace OroNugetServer.Domain.Entities;

public sealed class Package(
    string title,
    PackageVersion version,
    IEnumerable<string> authors,
    string description) : EntityBase
{
    public string Title { get; private set; } = title;
    public PackageVersion Version { get; private set; } = version;
    public IEnumerable<string> Authors { get; private set; } = authors;
    public string Description { get; private set; } = description;
    public Uri? IconUrl { get; set; }
    public Uri? ProjectUrl { get; set; }
    public bool RequireLicenseAcceptance { get; set; }
    public string? Summary { get; set; }
    public string? ReleaseNotes { get; set; }
    public IEnumerable<string> Dependencies { get; set; } = [];
    public string? Copyright { get; set; }
    public string? Tags { get; set; }
    public bool Listed { get; set; }
    public string? Language { get; set; }
    public long PackageSize { get; set; }
    public string? PackageHash { get; set; }
    public string? FullPath { get; set; }
    public int DownloadCount { get; }
    public IEnumerable<string> DevopmentDependencies { get; } = [];
    public bool NeedDevelopmentDependencies { get; }
}
