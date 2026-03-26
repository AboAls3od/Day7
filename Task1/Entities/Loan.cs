using System;

namespace LibraryManagementSystem.Entities
{
    public class Loan
    {
        public int Id { get; set; }

        public string BorrowerName { get; set; } = null!;

        public DateTime LoanDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public int BookId { get; set; }

        public virtual Book Book { get; set; } = null!;
    }
}
