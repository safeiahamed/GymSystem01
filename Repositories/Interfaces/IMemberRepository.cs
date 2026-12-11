using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
         Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
         Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
         Task<int> AddAsync(Member member, CancellationToken ct = default);
         Task<bool> AnyAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
         Task<Member?> GetFirstOrDefaultAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
         Task<int> UpdateAsync(CancellationToken ct = default);
         Task<int> DeleteAsync(Member member, CancellationToken ct = default);

    }
}
