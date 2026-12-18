using GymSystem.Contexts;
using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IGenericRepository<TEntitiy> where TEntitiy: BaseEntity
    {
        Task<IEnumerable<TEntitiy>> GetAllAsync(CancellationToken ct = default);
        Task<TEntitiy?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntitiy member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntitiy, bool>> exp, CancellationToken ct = default);
        Task<TEntitiy?> GetFirstOrDefaultAsync(Expression<Func<TEntitiy, bool>> exp, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(TEntitiy member, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<TEntitiy, bool>>? exp, CancellationToken ct = default);
    }
}
