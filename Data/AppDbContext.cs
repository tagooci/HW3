using Microsoft.EntityFrameworkCore;

/// <summary>
/// Application database context.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// Creates a database context.
    /// </summary>
    /// <param name="options">Context options.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Creates a database context for direct construction.
    /// </summary>
    public AppDbContext()
    {
    }

    /// <summary>
    /// Servers table.
    /// </summary>
    public DbSet<Server> Servers => Set<Server>();

    /// <summary>
    /// Databases table.
    /// </summary>
    public DbSet<DatabaseInfo> Databases => Set<DatabaseInfo>();

    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            options.UseSqlite("Data Source=app.db");
        }
    }
}
