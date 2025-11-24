using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CategoryTreePerformance.Data;

// Design-time factory for Entity Framework migrations
// This helps EF Core tools create the DbContext during migration operations
public class CategoryDbContextFactory : IDesignTimeDbContextFactory<CategoryDbContext>
{
    public CategoryDbContext CreateDbContext(string[] args)
    {
        // Connection string for design-time operations (migrations)
        // This can be different from runtime connection string
        var connectionString = "Server=.;Database=CategoryDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

        var optionsBuilder = new DbContextOptionsBuilder<CategoryDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new CategoryDbContext(optionsBuilder.Options);
    }
}

