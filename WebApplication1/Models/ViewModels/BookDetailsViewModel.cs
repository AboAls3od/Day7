namespace WebApplication1.Models.ViewModels
{
    public class BookDetailsViewModel
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public string Title { get; set; } = null!;
        public string AuthorName { get; set; } = null!;
        public string ISBN { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public int PublishYear { get; set; }
        public bool IsAvailable { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public List<AttachmentViewModel> Attachments { get; set; } = new();
    }

    public class AttachmentViewModel
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
    }
}
