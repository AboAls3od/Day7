using System.Collections.Generic;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Entities
{
    public class Author
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public virtual ICollection<Book> Books { get; set; } = new HashSet<Book>();
    }
}
