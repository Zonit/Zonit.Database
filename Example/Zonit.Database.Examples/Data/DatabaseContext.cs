using Microsoft.EntityFrameworkCore;
using Zonit.Database.Examples.Entities;
using Zonit.Database.SqlServer;

namespace Zonit.Database.Examples.Data;

/*
 * Migration command: dotnet ef migrations add Examples_v1 
 */
internal class DatabaseContext(DbContextOptions<DatabaseContext> options) : DatabaseContextBase<DatabaseContext>(options)
{
    public DbSet<Blog> Blogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ✅ Simplified table naming (replaces manual foreach loop)
        modelBuilder.SetPrefix("Zonit", "Examples");

        // ✅ Call base - automatically:
        // - Ignores extension properties (no [NotMapped] needed)
        // - Configures Zonit Value Objects
        base.OnModelCreating(modelBuilder);
    }
}