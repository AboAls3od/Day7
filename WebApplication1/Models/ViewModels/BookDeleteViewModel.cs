namespace WebApplication1.Models.ViewModels
{
    public class BookDeleteViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string AuthorName { get; set; } = null!;
        public string ISBN { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public int PublishYear { get; set; }
    }
}
