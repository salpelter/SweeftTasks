using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SchoolApp.Database;

public sealed class SchoolAppDbContextFactory : IDesignTimeDbContextFactory<SchoolAppDbContext>
{
    public SchoolAppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SchoolAppDbContext>()
            .UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB;Database=GameStoreDb;Trusted_Connection=true;MultipleActiveResultSets=true")
            .Options;

        return new SchoolAppDbContext(options);
    }
}