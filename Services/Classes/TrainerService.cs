using AutoMapper;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Trainer;

namespace GymSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepo;
        private readonly IMapper mapper;
        private readonly ISessionRepository sessionRepo;

        public TrainerService(ITrainerRepository trainerRepo,IMapper mapper,ISessionRepository sessionRepo)
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
            this.sessionRepo = sessionRepo;
        }

        public async Task<IEnumerable<TrainerViewModel?>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var trainers=await trainerRepo.GetAllAsync(ct);
            var trainerVM = mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
            return trainerVM;
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if(trainer is null) return null;
            var trainerVM=mapper.Map<TrainerViewModel>(trainer);
            return trainerVM;
        }

        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if(await trainerRepo.AnyAsync(T=>T.Email == createTrainer.Email)) return false;
            if(await trainerRepo.AnyAsync(T=>T.Phone == createTrainer.Phone)) return false;
            var trainerVM = mapper.Map<Trainer>(createTrainer);
            var result= await trainerRepo.AddAsync(trainerVM) > 0;
            return result;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefaultAsync(T => T.Id == id, ct);
            if (trainer is null) return null;
            var trainerVM= mapper.Map<TrainerToUpdateViewModel>(trainer);
            return trainerVM;
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel updateTrainer, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefaultAsync(T => T.Id == id, ct);
            if (trainer is null) return false;
            if (await trainerRepo.AnyAsync(T => T.Email == updateTrainer.Email && T.Id != id)) return false;
            if (await trainerRepo.AnyAsync(T => T.Phone == updateTrainer.Phone && T.Id != id)) return false;

            mapper.Map(updateTrainer, trainer);
            return await trainerRepo.UpdateAsync(ct) > 0;

        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefaultAsync(T => T.Id == id, ct);
            if(trainer is null) return false;
            //Business Rule -> You cannot Delete Trainer Has Future Seesion
            var flag = await sessionRepo.AnyAsync(T => T.Id == id && T.EndDate > DateTime.Now, ct);
            if(flag) return false;
            return await trainerRepo.DeleteAsync(trainer, ct) > 0;
        }
    }
}
