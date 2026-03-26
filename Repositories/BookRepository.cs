using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Repositories
{
    public class BookRepository : BaseRepository<Book>
    {
        public BookRepository(LibraryContext context) : base(context)
        {
        }

        public Book GetBookWithDetails(int id)
        {
            return _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Include(b => b.Attachments)
                .FirstOrDefault(b => b.Id == id);
        }

        public List<Book> GetFilteredBooks(string searchTerm, int categoryId, decimal minPrice, decimal maxPrice, string sortBy, int pageNumber = 1, int pageSize = 0)
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .AsQueryable();

            if (string.IsNullOrEmpty(searchTerm) == false)
            {
                query = query.Where(b => b.Title.Contains(searchTerm) || b.Author.Name.Contains(searchTerm));
            }

            if (categoryId > 0)
            {
                query = query.Where(b => b.CategoryId == categoryId);
            }

            if (minPrice > 0)
            {
                query = query.Where(b => b.Price >= minPrice);
            }

            if (maxPrice > 0)
            {
                query = query.Where(b => b.Price <= maxPrice);
            }

            if (sortBy == "price")
            {
                query = query.OrderBy(b => b.Price);
            }
            else if (sortBy == "date")
            {
                query = query.OrderByDescending(b => b.PublishYear);
            }
            else
            {
                query = query.OrderBy(b => b.Title); 
            }

            if (pageSize > 0)
            {
                query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
            }

            return query.ToList();
        }
    }
}
