namespace OroNugetServer.Persistence.Data;

public class NugetServerDbContext : DbContext
{
    public NugetServerDbContext(DbContextOptions<NugetServerDbContext> options) : base(options)
    {
    }

    public DbSet<Package> Packages { get; set; }

    /// <summary>
    /// On model creating database, and specific change model
    /// </summary>
    /// <param name="modelBuilder">Model builder application</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Package>(config =>
        {
            config.ToTable("packages").HasKey(p => p.Id);
            config.OwnsOne(p => p.Version, nb =>
            {
                nb.Property(v => v.Value)
                .HasColumnName("version")
                .IsRequired();
                nb.WithOwner();
            });
        });

        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(assembly: Assembly.GetExecutingAssembly());
    }
}