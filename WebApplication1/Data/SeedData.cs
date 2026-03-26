using LibraryManagementSystem.Entities;
using LibraryManagementSystem;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace WebApplication1.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new LibraryContext(
                serviceProvider.GetRequiredService<DbContextOptions<LibraryContext>>()))
            {
                // Look for any books.
                if (context.Books.Any())
                {
                    return;   // DB has been seeded
                }

                var author1 = new Author { Name = "F. Scott Fitzgerald" };
                var author2 = new Author { Name = "Harper Lee" };
                var author3 = new Author { Name = "George Orwell" };
                var author4 = new Author { Name = "Stephen Hawking" };

                var cat1 = new Category { Name = "Fiction" };
                var cat2 = new Category { Name = "Dystopian" };
                var cat3 = new Category { Name = "Science" };

                context.Authors.AddRange(author1, author2, author3, author4);
                context.Categories.AddRange(cat1, cat2, cat3);
                context.SaveChanges();

                context.Books.AddRange(
                    new Book { Title = "The Great Gatsby", ISBN = "978-0743273565", PublishYear = 1925, Price = 15.99m, Author = author1, Category = cat1 },
                    new Book { Title = "To Kill a Mockingbird", ISBN = "978-0061120084", PublishYear = 1960, Price = 12.50m, Author = author2, Category = cat1 },
                    new Book { Title = "1984", ISBN = "978-0451524935", PublishYear = 1949, Price = 10.99m, Author = author3, Category = cat2 },
                    new Book { Title = "A Brief History of Time", ISBN = "978-0553380163", PublishYear = 1988, Price = 18.75m, Author = author4, Category = cat3 }
                );

                context.SaveChanges();
            }
        }
    }
}
