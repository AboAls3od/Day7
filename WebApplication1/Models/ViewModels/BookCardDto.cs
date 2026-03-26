namespace WebApplication1.Models.ViewModels
{
    /// <summary>
   
    /// </summary>
    public class BookCardDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string AuthorName { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public int PublishYear { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
    }
}
