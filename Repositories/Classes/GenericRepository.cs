using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class GenericRepository<TEntitiy> : IGenericRepository<TEntitiy> where TEntitiy : BaseEntity
    {
        private readonly GymDbContext dbContext;

        public GenericRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<TEntitiy>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntitiy>().AsNoTracking().ToListAsync();
        }

        public async Task<TEntitiy?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntitiy>().FindAsync([id], ct);
        }

        public async Task<TEntitiy?> GetFirstOrDefaultAsync(Expression<Func<TEntitiy, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntitiy>().FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> AddAsync(TEntitiy member, CancellationToken ct = default)
        {
            await dbContext.AddAsync(member, ct);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntitiy member, CancellationToken ct = default)
        {
            dbContext.Set<TEntitiy>().Remove(member);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntitiy, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntitiy>().AnyAsync(exp, ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<TEntitiy, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ? await dbContext.Set<TEntitiy>().CountAsync(ct) :
                await dbContext.Set<TEntitiy>().CountAsync(exp, ct);
        }
    }
}
