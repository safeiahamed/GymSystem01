using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> exp, CancellationToken ct = default);
    }
}
