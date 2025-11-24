using Microsoft.EntityFrameworkCore;
using CategoryTreePerformance.Data;
using CategoryTreePerformance.Models;

namespace CategoryTreePerformance.Services;

public class EfCategoryService
{
    private readonly CategoryDbContext _context;

    public EfCategoryService(CategoryDbContext context)
    {
        _context = context;
    }

    public List<Category> BuildCategoryTree()
    {
        // Load all categories with their children recursively
        var allCategories = _context.Categories
            .Include(c => c.Children)
            .ThenInclude(c => c.Children)
            .ThenInclude(c => c.Children)
            .ThenInclude(c => c.Children)
            .ToList();

        // Build tree starting from root categories (ParentId is null)
        var rootCategories = allCategories
            .Where(c => c.ParentId == null)
            .ToList();

        return rootCategories;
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

