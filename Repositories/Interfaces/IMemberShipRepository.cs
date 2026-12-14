using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IMemberShipRepository:IGenericRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMemberShipsWithPlansAndMembersAsync(Expression<Func<MemberShip, bool>>? exp, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);

    }
}
