using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        //inject DbContext to the DI Container
        public MemberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.FindAsync([id], ct);
        }
        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            await dbContext.Members.AddAsync(member, ct);
            return await SaveAsync(ct);

        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Members.AnyAsync(exp, ct);
        }

        public async Task<Member?> GetFirstOrDefaultAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Members.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
           dbContext.Members.Remove(member);
            return await SaveAsync(ct);
        }
    }
}
