using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
        Task<Trainer?> GetFirstOrDefaultAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);
    }
}
