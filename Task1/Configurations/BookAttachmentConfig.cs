using LibraryManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations
{
    public class BookAttachmentConfig : IEntityTypeConfiguration<BookAttachment>
    {
        public void Configure(EntityTypeBuilder<BookAttachment> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.FileName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(a => a.FilePath)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasOne(a => a.Book)
                .WithMany(b => b.Attachments)
                .HasForeignKey(a => a.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
