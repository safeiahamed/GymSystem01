using AutoMapper;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.MemberShip;

namespace GymSystem.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository memberShipRepo;
        private readonly IMapper mapper;
        private readonly IMemberRepository memberRepo;
        private readonly IPlanRepository planRepo;

        public MemberShipService(IMemberShipRepository memberShipRepo,IMapper mapper,IMemberRepository memberRepo,IPlanRepository planRepo)
        {
            this.memberShipRepo = memberShipRepo;
            this.mapper = mapper;
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
            var memberShips = await memberShipRepo.GetAllMemberShipsWithPlansAndMembersAsync(null, ct);
            var memberShipsVM = mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);
            return memberShipsVM;
        }

        public async Task<IEnumerable<MembersSelectListViewModel>> GetMembersForDropDownListAsync(CancellationToken ct = default)
        {
            var members=await memberRepo.GetAllAsync(ct);
            var membersVM = mapper.Map<IEnumerable<MembersSelectListViewModel>>(members);
            return membersVM;
        }

        public async Task<IEnumerable<PlansSelectListViewModel>> GetPlansForDropDownListAsync(CancellationToken ct = default)
        {
            var plans=await planRepo.GetAllAsync(P=>P.IsActive==true,ct);
            var plansVM = mapper.Map<IEnumerable<PlansSelectListViewModel>>(plans);
            return plansVM;
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShip, CancellationToken ct=default )
        {
            if(!await memberRepo.AnyAsync(M=>M.Id==createMemberShip.MemberId)) return false;
            var plan = await planRepo.GetByIdAsync(createMemberShip.PlanId);
            if(plan is null||!plan.IsActive) return false;
            var startDate=createMemberShip.StartDate??DateTime.Now;
            if(startDate.Date<DateTime.Now) return false;
            var latestEndDate = await memberShipRepo.GetLatestEndDateAsync(createMemberShip.MemberId, DateTime.Now);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value) startDate = latestEndDate.Value;
            var memberShip = new MemberShip()
            {
                MemberId = createMemberShip.MemberId,
                PlanId = createMemberShip.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await memberShipRepo.AddAsync(memberShip, ct) > 0;
        }

        public async Task<bool> CancelMemberShipAsync(int memberShipId, CancellationToken ct = default)
        {
            var memberShip = await memberShipRepo.GetFirstOrDefaultAsync(M => M.Id == memberShipId, ct);
            if(memberShip is null) return false;
            if (memberShip.StartDate > DateTime.Now)
            {
                return await memberShipRepo.DeleteAsync(memberShip) > 0;
            }
            else
            {
                memberShip.EndDate = DateTime.Now;
                memberShip.UpdatedAt= DateTime.Now;
                return await memberShipRepo.UpdateAsync(ct) > 0;
            }
        }
    }
}
