using GymSystem.ViewModels.MemberShip;

namespace GymSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlansSelectListViewModel>> GetPlansForDropDownListAsync(CancellationToken ct = default);
        Task<IEnumerable<MembersSelectListViewModel>> GetMembersForDropDownListAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShip, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int memberShipId, CancellationToken ct = default);

    }
}
