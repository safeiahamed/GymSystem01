using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>,IMemberShipRepository
    {
        private readonly GymDbContext dbContext;

        public MemberShipRepository(GymDbContext dbContext):base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMemberShipsWithPlansAndMembersAsync(Expression<Func<MemberShip, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ?
                await dbContext.MembersShip.Include(M => M.Member).Include(M => M.Plan).ToListAsync(ct) :
                await dbContext.MembersShip.Include(M => M.Member).Include(M => M.Plan).Where(exp).ToListAsync(ct);

        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.MembersShip.Where(M => M.MemberId == memberId && M.EndDate > now).MaxAsync( M => (DateTime?)M.EndDate);
        }
    }
}
