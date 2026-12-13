using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace Zonit.Database.Examples.Data;

/// <summary>
/// Only factory migration
/// </summary>
internal class DatabaseContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DatabaseContext>();

        optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Zonit.Database.Examples;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true;");

        return new DatabaseContext(optionsBuilder.Options);
    }
}