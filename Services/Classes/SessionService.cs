using AutoMapper;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Session;

namespace GymSystem.Services.Classes
{
    public class SessionService : ISessionSercvice
    {
        private readonly ISessionRepository sessionRepo;
        private readonly IMapper mapper;
        private readonly ITrainerRepository trainerRepo;

        public SessionService(ISessionRepository sessionRepo,IMapper mapper,ITrainerRepository trainerRepo)
        {
            this.sessionRepo = sessionRepo;
            this.mapper = mapper;
            this.trainerRepo = trainerRepo;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await sessionRepo.GetAllAsync(ct);
            var sessionVM = mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            return sessionVM;
        }

        public async Task<SessionViewModel> GetSessionbyIdAsync(int id, CancellationToken ct = default)
        {
            var session =await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return null;
            var sessionVM = mapper.Map<SessionViewModel>(session);
            return sessionVM;
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownListAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);
            var trainerVM = mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
            return trainerVM;
        }
        public async Task<bool> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            if(!await trainerRepo.AnyAsync(M=>M.Id==createSession.TrainerId)) return false;
            if (createSession.StartDate < DateTime.Now) return false;
            if (createSession.EndDate <= createSession.StartDate) return false;
            if (createSession.Capacity < 1 || createSession.Capacity > 25) return false;
            var session = new Session()
            {
                Description = createSession.Description,
                StartDate = createSession.StartDate,
                EndDate = createSession.EndDate,
                Capacity = createSession.Capacity,
                TrainerId = createSession.TrainerId,
            };
            return await sessionRepo.AddAsync(session) > 0;
        }

        public async Task<UpdateSessionViewModel> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return null;
            var sessionVM=mapper.Map<UpdateSessionViewModel>(session);
            return sessionVM;
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if(session is null) return false;
            //only Upcomming sessions can be edited
            if (session.StartDate <= DateTime.Now)
                return false;
            if (!await trainerRepo.AnyAsync(M => M.Id == updateSession.TrainerId)) return false;
            if (updateSession.StartDate < DateTime.Now) return false;
            if (updateSession.EndDate <= updateSession.StartDate) return false;
            mapper.Map(updateSession, session);
            return await sessionRepo.UpdateAsync(ct) > 0;

        }

        public async Task<SessionViewModel> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return null;
            var sessionVM= mapper.Map<SessionViewModel>(session);
            return sessionVM;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if(session is null) return false;
            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now)
                return false;
            return await sessionRepo.DeleteAsync(session) > 0;
        }
    }
}
