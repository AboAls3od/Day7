using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Repositories
{
    public class CategoryRepository : BaseRepository<Category>
    {
        public CategoryRepository(LibraryContext context) : base(context)
        {
        }

        // Customization: Get Category with all its associated Books
        public Category GetCategoryWithBooks(int id)
        {
            return _context.Categories
                .Include(c => c.Books)
                .ThenInclude(b => b.Author) // Optionally bring in the author for each book
                .FirstOrDefault(c => c.Id == id);
        }

        // Customization: Get all categories ordered alphabetically by name
        public List<Category> GetCategoriesOrderedByName()
        {
            return _context.Categories
                .OrderBy(c => c.Name)
                .ToList();
        }

        // Customization: Get Category by its strict name
        public Category GetCategoryByName(string name)
        {
            return _context.Categories
                .FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
        }

        // Customization: Search categories by partial name
        public List<Category> SearchCategories(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll().ToList();

            return _context.Categories
                .Where(c => c.Name.Contains(searchTerm))
                .OrderBy(c => c.Name)
                .ToList();
        }
    }
}
