using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CategoryTreePerformance.Data;
using CategoryTreePerformance.Services;

namespace CategoryTreePerformance;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Category Tree Performance Comparison");
        Console.WriteLine("=====================================\n");

        // Setup connection string - Update this to match your SQL Server instance
        var connectionString = "Server=.;Database=CategoryDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

        // Configure services
        var services = new ServiceCollection();
        services.AddDbContext<CategoryDbContext>(options =>
            options.UseSqlServer(connectionString));

        var serviceProvider = services.BuildServiceProvider();

        // Ensure database is created and migrated
        using (var scope = serviceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<CategoryDbContext>();
            
            Console.WriteLine("Creating database and applying migrations...");
            context.Database.EnsureCreated();
            Console.WriteLine("Database created successfully.\n");

            // Seed data
            var seeder = new DataSeeder(context);
            seeder.SeedData();
            Console.WriteLine();

            // Create stored procedure
            var spService = new StoredProcedureCategoryService(context);
            Console.WriteLine("Creating stored procedure...");
            spService.CreateStoredProcedure();
            Console.WriteLine("Stored procedure created successfully.\n");
        }

        // Performance comparison
        Console.WriteLine("Starting Performance Comparison...");
        Console.WriteLine("==================================\n");

        const int iterations = 10;

        // Test Entity Framework + LINQ approach
        Console.WriteLine("Testing Entity Framework + LINQ Approach:");
        Console.WriteLine("----------------------------------------");
        var efTimes = new List<long>();

        for (int i = 0; i < iterations; i++)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<CategoryDbContext>();
            var efService = new EfCategoryService(context);

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var efTree = efService.BuildCategoryTree();
            stopwatch.Stop();

            efTimes.Add(stopwatch.ElapsedMilliseconds);

            if (i == 0)
            {
                Console.WriteLine("\nCategory Tree (First Run):");
                efService.DisplayCategoryTree(efTree);
                Console.WriteLine();
            }
        }

        var efAvgTime = efTimes.Average();
        var efMinTime = efTimes.Min();
        var efMaxTime = efTimes.Max();

        Console.WriteLine($"Average Time: {efAvgTime:F2} ms");
        Console.WriteLine($"Min Time: {efMinTime} ms");
        Console.WriteLine($"Max Time: {efMaxTime} ms");
        Console.WriteLine();

        // Test Stored Procedure approach
        Console.WriteLine("Testing T-SQL Stored Procedure Approach:");
        Console.WriteLine("----------------------------------------");
        var spTimes = new List<long>();

        for (int i = 0; i < iterations; i++)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<CategoryDbContext>();
            var spService = new StoredProcedureCategoryService(context);

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var spTree = spService.BuildCategoryTree();
            stopwatch.Stop();

            spTimes.Add(stopwatch.ElapsedMilliseconds);

            if (i == 0)
            {
                Console.WriteLine("\nCategory Tree (First Run):");
                spService.DisplayCategoryTree(spTree);
                Console.WriteLine();
            }
        }

        var spAvgTime = spTimes.Average();
        var spMinTime = spTimes.Min();
        var spMaxTime = spTimes.Max();

        Console.WriteLine($"Average Time: {spAvgTime:F2} ms");
        Console.WriteLine($"Min Time: {spMinTime} ms");
        Console.WriteLine($"Max Time: {spMaxTime} ms");
        Console.WriteLine();

        // Comparison Summary
        Console.WriteLine("Performance Comparison Summary:");
        Console.WriteLine("===============================");
        Console.WriteLine($"EF + LINQ Average: {efAvgTime:F2} ms");
        Console.WriteLine($"Stored Procedure Average: {spAvgTime:F2} ms");
        Console.WriteLine($"Performance Difference: {Math.Abs(efAvgTime - spAvgTime):F2} ms");
        
        if (spAvgTime < efAvgTime)
        {
            var improvement = ((efAvgTime - spAvgTime) / efAvgTime) * 100;
            Console.WriteLine($"Stored Procedure is {improvement:F1}% faster");
        }
        else
        {
            var improvement = ((spAvgTime - efAvgTime) / spAvgTime) * 100;
            Console.WriteLine($"EF + LINQ is {improvement:F1}% faster");
        }

        Console.WriteLine("\n==========================================");
        Console.WriteLine("RECOMMENDATION:");
        Console.WriteLine("==========================================");
        Console.WriteLine("For this scenario, I would prefer the STORED PROCEDURE approach because:");
        Console.WriteLine("1. Better Performance: Stored procedures execute closer to the data,");
        Console.WriteLine("   reducing network round trips and leveraging database optimization.");
        Console.WriteLine("2. Recursive CTEs: SQL Server's recursive CTE is highly optimized");
        Console.WriteLine("   for hierarchical queries and tree structures.");
        Console.WriteLine("3. Scalability: As the category tree grows, stored procedures maintain");
        Console.WriteLine("   better performance characteristics.");
        Console.WriteLine("4. Reduced Memory: Less data transfer and in-memory processing.");
        Console.WriteLine();
        Console.WriteLine("However, EF + LINQ approach offers:");
        Console.WriteLine("- Better type safety and compile-time checking");
        Console.WriteLine("- Easier to maintain and test");
        Console.WriteLine("- More flexible for complex business logic");
        Console.WriteLine("- Better integration with application code");
        Console.WriteLine();
        Console.WriteLine("For production systems, consider:");
        Console.WriteLine("- Using stored procedures for read-heavy, performance-critical queries");
        Console.WriteLine("- Using EF + LINQ for complex business logic and write operations");
        Console.WriteLine("- Implementing caching for frequently accessed category trees");
        Console.WriteLine("- Using materialized paths or closure tables for very large hierarchies");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}

