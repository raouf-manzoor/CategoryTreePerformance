using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using CategoryTreePerformance.Data;
using CategoryTreePerformance.Models;

namespace CategoryTreePerformance.Services;

public class StoredProcedureCategoryService
{
    private readonly CategoryDbContext _context;
    private readonly string _connectionString;

    public StoredProcedureCategoryService(CategoryDbContext context)
    {
        _context = context;
        _connectionString = context.Database.GetConnectionString() ?? throw new InvalidOperationException("Connection string not found");
    }

    public void CreateStoredProcedure()
    {
        // Drop the procedure if it exists (execute separately)
        var dropSql = @"
        IF OBJECT_ID('dbo.GetCategoryTree', 'P') IS NOT NULL
            DROP PROCEDURE dbo.GetCategoryTree;";

        // Create the stored procedure (execute separately)
        var createSql = @"
        CREATE PROCEDURE dbo.GetCategoryTree
        AS
        BEGIN
            SET NOCOUNT ON;
            
            WITH CategoryHierarchy AS (
                -- Anchor: Root categories
                SELECT 
                    Id,
                    Name,
                    ParentId,
                    Level,
                    CAST(Name AS NVARCHAR(MAX)) AS HierarchyPath,
                    0 AS SortOrder
                FROM Categories
                WHERE ParentId IS NULL
                
                UNION ALL
                
                -- Recursive: Child categories
                SELECT 
                    c.Id,
                    c.Name,
                    c.ParentId,
                    c.Level,
                    CAST(ch.HierarchyPath + ' > ' + c.Name AS NVARCHAR(MAX)) AS HierarchyPath,
                    ch.SortOrder + 1 AS SortOrder
                FROM Categories c
                INNER JOIN CategoryHierarchy ch ON c.ParentId = ch.Id
            )
            SELECT 
                Id,
                Name,
                ParentId,
                Level,
                HierarchyPath
            FROM CategoryHierarchy
            ORDER BY SortOrder, Name;
        END";

        // Execute drop and create in separate calls (GO is not needed)
        _context.Database.ExecuteSqlRaw(dropSql);
        _context.Database.ExecuteSqlRaw(createSql);
    }

    public List<Category> BuildCategoryTree()
    {
        var categories = new List<Category>();
        var categoryDict = new Dictionary<int, Category>();

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand("EXEC GetCategoryTree", connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var category = new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                ParentId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                Level = reader.GetInt32(3)
            };

            categoryDict[category.Id] = category;
            categories.Add(category);
        }

        // Build parent-child relationships
        foreach (var category in categories)
        {
            if (category.ParentId.HasValue && categoryDict.ContainsKey(category.ParentId.Value))
            {
                var parent = categoryDict[category.ParentId.Value];
                parent.Children.Add(category);
                category.Parent = parent;
            }
        }

        // Return root categories
        return categories.Where(c => c.ParentId == null).ToList();
    }

    public void DisplayCategoryTree(List<Category> categories, int indent = 0)
    {
        foreach (var category in categories.OrderBy(c => c.Name))
        {
            var indentString = new string(' ', indent * 2);
            Console.WriteLine($"{indentString}├─ {category.Name} (ID: {category.Id}, Level: {category.Level})");
            
            if (category.Children.Any())
            {
                DisplayCategoryTree(category.Children, indent + 1);
            }
        }
    }
}

