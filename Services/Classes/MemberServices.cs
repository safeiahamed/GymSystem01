using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Member;

namespace GymSystem.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IMemberRepository memberRepo;

        public MemberServices(IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members=await memberRepo.GetAllAsync(ct);
            var memberVM = members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString(),
            });
            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDeatailsAsync(int id, CancellationToken ct = default)
        {
            var member= await memberRepo.GetByIdAsync(id,ct);
            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
            };
            return memberVM;
        }
    }
}
