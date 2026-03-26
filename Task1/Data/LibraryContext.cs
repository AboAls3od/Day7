using LibraryManagementSystem.Configurations;
using LibraryManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace LibraryManagementSystem
{
    /// <summary>
    /// LibraryContext — main EF Core context.
    /// Inherits IdentityDbContext&lt;Librarian&gt; so that Librarians (staff) can log in.
    /// Members are the library patrons stored as a regular EF entity.
    /// </summary>
    public class LibraryContext : IdentityDbContext<Librarain>
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        // ── Library tables ──────────────────────────────────────────────
        public DbSet<Book>           Books           => Set<Book>();
        public DbSet<Author>         Authors         => Set<Author>();
        public DbSet<Category>       Categories      => Set<Category>();
        public DbSet<Loan>           Loans           => Set<Loan>();
        public DbSet<BookAttachment> BookAttachments => Set<BookAttachment>();
        
        // Members are part of the wider sample domain (Identity patrons).
        // They are required for the repository layer to compile.
        public DbSet<Member>         Members         => Set<Member>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new AuthorConfiguration());
            modelBuilder.ApplyConfiguration(new BookConfiguration());
            modelBuilder.ApplyConfiguration(new BookAttachmentConfig());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new LoanConfiguration());
            modelBuilder.ApplyConfiguration(new MemberConfig());
            // Identity user type is Librarain (authenticated login user).
        }
    }
}