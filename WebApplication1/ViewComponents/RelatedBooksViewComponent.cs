using LibraryManagementSystem;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models.ViewModels;

namespace WebApplication1.ViewComponents
{
    public class RelatedBooksViewComponent : ViewComponent
    {
        private readonly LibraryContext _context;

        public RelatedBooksViewComponent(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int categoryId, int authorId, int publishYear, int excludeBookId)
        {
            var related = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .Include(b => b.Loans)
                .Where(b =>
                    b.Id != excludeBookId &&
                    (b.CategoryId == categoryId || b.AuthorId == authorId || b.PublishYear == publishYear))
                .OrderByDescending(b => b.CategoryId == categoryId)
                .ThenByDescending(b => b.AuthorId == authorId)
                .ThenByDescending(b => b.PublishYear == publishYear)
                .ThenBy(b => b.Title)
                .Take(6)
                .Select(b => new BookCardDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    AuthorName = b.Author.Name,
                    CategoryName = b.Category.Name,
                    PublishYear = b.PublishYear,
                    ImageUrl = b.ImageUrl,
                    IsAvailable = !b.Loans.Any(l => l.ReturnDate == null)
                })
                .ToListAsync();

            return View(related);
        }
    }
}
