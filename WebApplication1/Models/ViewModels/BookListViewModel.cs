using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Models.ViewModels
{
    public class BookListViewModel
    {
        public IEnumerable<BookIndexViewModel> Books { get; set; } = new List<BookIndexViewModel>();
        
        // Filters
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortBy { get; set; }

        public SelectList? Categories { get; set; }
    }
}
