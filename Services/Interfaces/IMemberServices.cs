using GymSystem.ViewModels.Member;

namespace GymSystem.Services.Interfaces
{
    public interface IMemberServices
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDeatailsAsync(int id, CancellationToken ct = default);
    }
}
