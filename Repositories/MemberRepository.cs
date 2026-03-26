using LibraryManagementSystem.Entities;
using LibraryManagementSystem;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Repositories
{
    public class MemberRepository : BaseRepository<Member>
    {
        public MemberRepository(LibraryContext context)
            : base(context)
        {
        }

        public Member? GetByEmail(string email)
        {
            return _context.Members.FirstOrDefault(m => m.Email == email);
        }

        public Task<Member?> GetByEmailAsync(string email)
        {
            return _context.Members.FirstOrDefaultAsync(m => m.Email == email);
        }
    }
}
