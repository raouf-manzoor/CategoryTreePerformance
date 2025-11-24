using CategoryTreePerformance.Data;
using CategoryTreePerformance.Models;
using Microsoft.EntityFrameworkCore;

namespace CategoryTreePerformance.Services;

public class DataSeeder
{
    private readonly CategoryDbContext _context;

    public DataSeeder(CategoryDbContext context)
    {
        _context = context;
    }

    public void SeedData()
    {
        if (_context.Categories.Any())
        {
            Console.WriteLine("Database already seeded. Skipping seed operation.");
            return;
        }

        var categories = new List<Category>();

        // Level 1 - Root categories
        var electronics = new Category { Id = 1, Name = "Electronics", ParentId = null, Level = 1 };
        var clothing = new Category { Id = 2, Name = "Clothing", ParentId = null, Level = 1 };
        var books = new Category { Id = 3, Name = "Books", ParentId = null, Level = 1 };
        var home = new Category { Id = 4, Name = "Home & Garden", ParentId = null, Level = 1 };

        categories.AddRange(new[] { electronics, clothing, books, home });

        // Level 2 - Electronics subcategories
        var computers = new Category { Id = 5, Name = "Computers", ParentId = 1, Level = 2 };
        var phones = new Category { Id = 6, Name = "Phones", ParentId = 1, Level = 2 };
        var audio = new Category { Id = 7, Name = "Audio", ParentId = 1, Level = 2 };

        // Level 2 - Clothing subcategories
        var mensClothing = new Category { Id = 8, Name = "Men's Clothing", ParentId = 2, Level = 2 };
        var womensClothing = new Category { Id = 9, Name = "Women's Clothing", ParentId = 2, Level = 2 };
        var kidsClothing = new Category { Id = 10, Name = "Kids' Clothing", ParentId = 2, Level = 2 };

        // Level 2 - Books subcategories
        var fiction = new Category { Id = 11, Name = "Fiction", ParentId = 3, Level = 2 };
        var nonFiction = new Category { Id = 12, Name = "Non-Fiction", ParentId = 3, Level = 2 };
        var textbooks = new Category { Id = 13, Name = "Textbooks", ParentId = 3, Level = 2 };

        // Level 2 - Home subcategories
        var furniture = new Category { Id = 14, Name = "Furniture", ParentId = 4, Level = 2 };
        var kitchen = new Category { Id = 15, Name = "Kitchen", ParentId = 4, Level = 2 };

        categories.AddRange(new[] { computers, phones, audio, mensClothing, womensClothing, kidsClothing, 
                                   fiction, nonFiction, textbooks, furniture, kitchen });

        // Level 3 - Computers subcategories
        var laptops = new Category { Id = 16, Name = "Laptops", ParentId = 5, Level = 3 };
        var desktops = new Category { Id = 17, Name = "Desktops", ParentId = 5, Level = 3 };
        var accessories = new Category { Id = 18, Name = "Computer Accessories", ParentId = 5, Level = 3 };

        // Level 3 - Phones subcategories
        var smartphones = new Category { Id = 19, Name = "Smartphones", ParentId = 6, Level = 3 };
        var accessoriesPhone = new Category { Id = 20, Name = "Phone Accessories", ParentId = 6, Level = 3 };

        // Level 3 - Audio subcategories
        var headphones = new Category { Id = 21, Name = "Headphones", ParentId = 7, Level = 3 };
        var speakers = new Category { Id = 22, Name = "Speakers", ParentId = 7, Level = 3 };

        // Level 3 - Men's Clothing subcategories
        var mensShirts = new Category { Id = 23, Name = "Shirts", ParentId = 8, Level = 3 };
        var mensPants = new Category { Id = 24, Name = "Pants", ParentId = 8, Level = 3 };
        var mensShoes = new Category { Id = 25, Name = "Shoes", ParentId = 8, Level = 3 };

        // Level 3 - Women's Clothing subcategories
        var womensDresses = new Category { Id = 26, Name = "Dresses", ParentId = 9, Level = 3 };
        var womensTops = new Category { Id = 27, Name = "Tops", ParentId = 9, Level = 3 };

        // Level 3 - Fiction subcategories
        var sciFi = new Category { Id = 28, Name = "Science Fiction", ParentId = 11, Level = 3 };
        var mystery = new Category { Id = 29, Name = "Mystery", ParentId = 11, Level = 3 };
        var romance = new Category { Id = 30, Name = "Romance", ParentId = 11, Level = 3 };

        categories.AddRange(new[] { laptops, desktops, accessories, smartphones, accessoriesPhone,
                                   headphones, speakers, mensShirts, mensPants, mensShoes,
                                   womensDresses, womensTops, sciFi, mystery, romance });

        // Level 4 - Laptops subcategories
        var gamingLaptops = new Category { Id = 31, Name = "Gaming Laptops", ParentId = 16, Level = 4 };
        var businessLaptops = new Category { Id = 32, Name = "Business Laptops", ParentId = 16, Level = 4 };
        var ultrabooks = new Category { Id = 33, Name = "Ultrabooks", ParentId = 16, Level = 4 };

        // Level 4 - Desktops subcategories
        var gamingDesktops = new Category { Id = 34, Name = "Gaming Desktops", ParentId = 17, Level = 4 };
        var workstations = new Category { Id = 35, Name = "Workstations", ParentId = 17, Level = 4 };

        // Level 4 - Computer Accessories subcategories
        var keyboards = new Category { Id = 36, Name = "Keyboards", ParentId = 18, Level = 4 };
        var mice = new Category { Id = 37, Name = "Mice", ParentId = 18, Level = 4 };
        var monitors = new Category { Id = 38, Name = "Monitors", ParentId = 18, Level = 4 };

        // Level 4 - Smartphones subcategories
        var androidPhones = new Category { Id = 39, Name = "Android Phones", ParentId = 19, Level = 4 };
        var iphones = new Category { Id = 40, Name = "iPhones", ParentId = 19, Level = 4 };

        // Level 4 - Headphones subcategories
        var wirelessHeadphones = new Category { Id = 41, Name = "Wireless Headphones", ParentId = 21, Level = 4 };
        var wiredHeadphones = new Category { Id = 42, Name = "Wired Headphones", ParentId = 21, Level = 4 };

        // Level 4 - Men's Shirts subcategories
        var tShirts = new Category { Id = 43, Name = "T-Shirts", ParentId = 23, Level = 4 };
        var dressShirts = new Category { Id = 44, Name = "Dress Shirts", ParentId = 23, Level = 4 };

        // Level 4 - Science Fiction subcategories
        var spaceOpera = new Category { Id = 45, Name = "Space Opera", ParentId = 28, Level = 4 };
        var cyberpunk = new Category { Id = 46, Name = "Cyberpunk", ParentId = 28, Level = 4 };

        categories.AddRange(new[] { gamingLaptops, businessLaptops, ultrabooks, gamingDesktops, workstations,
                                   keyboards, mice, monitors, androidPhones, iphones,
                                   wirelessHeadphones, wiredHeadphones, tShirts, dressShirts,
                                   spaceOpera, cyberpunk });

        // Use a transaction to ensure IDENTITY_INSERT is set in the same connection
        using var transaction = _context.Database.BeginTransaction();
        try
        {
            // Enable IDENTITY_INSERT to allow explicit ID values
            // Use fully qualified table name with schema (dbo is default)
            _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [dbo].[Categories] ON");

            _context.Categories.AddRange(categories);
            _context.SaveChanges();

            // Disable IDENTITY_INSERT
            _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [dbo].[Categories] OFF");

            // Commit the transaction
            transaction.Commit();
            Console.WriteLine($"Seeded {categories.Count} categories successfully.");
        }
        catch
        {
            // Rollback on error
            transaction.Rollback();

            // Ensure IDENTITY_INSERT is turned off even if rollback fails
            try
            {
                _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [dbo].[Categories] OFF");
            }
            catch { }

            throw;
        }

        Console.WriteLine($"Seeded {categories.Count} categories successfully.");
    }
}

