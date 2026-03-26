namespace LibraryManagementSystem.Entities
{
    public class BookAttachment
    {
        public int Id { get; set; }

        public string FileName { get; set; } = null!;

        public string FilePath { get; set; } = null!;

        public int BookId { get; set; }
        public virtual Book Book { get; set; } = null!;
    }
}
