using System.ComponentModel.DataAnnotations;
using WebApplication1.Models.Validation;

namespace WebApplication1.Models.ViewModels
{
    public class BookEditViewModel
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        [Display(Name = "Title")]
        public string Title { get; set; } = null!;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select an Author")]
        [Display(Name = "Author")]
        public int AuthorId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a Category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; } = null!;

        [Required]
        [Display(Name = "Publish Year")]
        [Range(1000, 2100)]
        public int PublishYear { get; set; }

        [Required]
        [Range(0, 1000000)]
        [Display(Name = "Price ($)")]
        public decimal Price { get; set; }

        [Display(Name = "Description")]
        [MultiLineDescription]
        public string? Description { get; set; }

        [Display(Name = "Cover Image")]
        public IFormFile? CoverImage { get; set; }

        public string? CurrentImageUrl { get; set; }

        [Display(Name = "New Attachments")]
        public List<IFormFile>? NewAttachments { get; set; }

        public List<AttachmentEditDto> ExistingAttachments { get; set; } = new();
        public List<int> AttachmentsToDelete { get; set; } = new();

        public List<AuthorOptionDto> Authors { get; set; } = new();
        public List<CategoryOptionDto> Categories { get; set; } = new();
    }

    public class AttachmentEditDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
    }
}
