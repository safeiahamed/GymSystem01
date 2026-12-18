using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>,IMemberRepository
    {
        private readonly GymDbContext dbContext;

        //inject DbContext to the DI Container
        public MemberRepository(GymDbContext dbContext):base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<string?> GetPhotoAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().Where(M => M.Id == id)
                .Select(M => M.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
