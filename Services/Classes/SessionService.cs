using AutoMapper;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Session;

namespace GymSystem.Services.Classes
{
    public class SessionService : ISessionSercvice
    {
        private readonly ISessionRepository sessionRepo;
        private readonly IMapper mapper;

        public SessionService(ISessionRepository sessionRepo,IMapper mapper)
        {
            this.sessionRepo = sessionRepo;
            this.mapper = mapper;
        }
        public async Task<SessionViewModel> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await sessionRepo.GetAllAsync(ct);
            var sessionVM = mapper.Map<SessionViewModel>(sessions);
            return sessionVM;
        }
    }
}
