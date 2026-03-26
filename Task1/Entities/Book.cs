using System.Collections.Generic;

namespace LibraryManagementSystem.Entities
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string ISBN { get; set; } = null!;

        public int PublishYear { get; set; }

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }

        public int AuthorId { get; set; }

        public virtual Author Author { get; set; } = null!;

        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;

        public virtual ICollection<Loan> Loans { get; set; } = new HashSet<Loan>();
        public virtual ICollection<BookAttachment> Attachments { get; set; } = new HashSet<BookAttachment>();
    }
}
