using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Plan;

namespace GymSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMemberShipRepository memberShipRepo;

        public PlanService(IPlanRepository planRepo,IMemberShipRepository memberShipRepo)
        {
            this.planRepo = planRepo;
            this.memberShipRepo = memberShipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {

            var plans = await planRepo.GetAllAsync(null);
            var planVM = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
            });
            return planVM;
        }

        public async Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id);
            if (plan == null || !plan.IsActive)
            {
                return null;
            }
            //you cannot Update Plan Already has Active MemberShip
            var HasMemberShips = await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShips)
            {
                return null;
            }
            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
            };
            return PlanVM;

        }

        public async Task<bool> UpdatedPlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var PlanDB = await planRepo.GetByIdAsync(id);
            if (PlanDB == null || !PlanDB.IsActive)
            {
              return false;
            }
            //you cannot Update Plan Already has Active MemberShip
            var HasMemberShips = await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShips)
            {
                return false;
            }

            PlanDB.Price = plan.Price;
            PlanDB.Description = plan.Description;
            PlanDB.DurationDays = plan.DurationDays;
            PlanDB.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                return true;
            }
            return false;



        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            //Get Plan From DB
            var plan =await planRepo.GetByIdAsync(id);
            if(plan is null)
            {
                return false;
            }
            var HasMemberShip=await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate>DateTime.Now, ct);
            if(HasMemberShip) return false;

            //Soft Delete
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await planRepo.UpdateAsync(ct) > 0;
        }
    }
}
