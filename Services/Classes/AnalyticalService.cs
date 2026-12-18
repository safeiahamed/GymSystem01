using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels;

namespace GymSystem.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepo;
        private readonly ITrainerRepository trainerRepo;
        private readonly ISessionRepository sessionRepo;
        private readonly IPlanRepository planRepo;
        private readonly IMemberShipRepository memberShipRepo;

        public AnalyticalService(IMemberRepository memberRepo,ITrainerRepository trainerRepo
            ,ISessionRepository sessionRepo,IPlanRepository planRepo,IMemberShipRepository memberShipRepo)
        {
            this.memberRepo = memberRepo;
            this.trainerRepo = trainerRepo;
            this.sessionRepo = sessionRepo;
            this.planRepo = planRepo;
            this.memberShipRepo = memberShipRepo;
        }
        public async Task<AnalyticsViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var activePlans = await planRepo.GetAllAsync(P => P.IsActive, ct);
            return new AnalyticsViewModel
            {
                TotalMembers = await memberRepo.CountAsync(null, ct),
                TotalTrainers = await trainerRepo.CountAsync(null, ct),
                ActiveMembers = await memberRepo.CountAsync(M => M.MemberSubscription.Any(S => S.StartDate <= now && S.EndDate > now), ct),
                UpcomingSessions = await sessionRepo.CountAsync(S => S.StartDate > now, ct),
                OngoingSessions = await sessionRepo.CountAsync(S => S.StartDate <= now && S.EndDate > now, ct),
                CompletedSessions = await sessionRepo.CountAsync(S => S.EndDate < now),
                ActivePlans = activePlans.Count()
            };
        }
    }
}
