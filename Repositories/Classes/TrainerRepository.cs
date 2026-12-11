using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FindAsync([id], ct);
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            await dbContext.Trainers.AddAsync(trainer, ct);
            return await SaveAsync(ct);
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

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.AnyAsync(exp, ct);
        }

        public async Task<Trainer?> GetFirstOrDefaultAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
             dbContext.Trainers.Remove(trainer);
             return await SaveAsync(ct);
        }
    }
}
