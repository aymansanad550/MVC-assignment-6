using AutoMapper;
using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories.Classes;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);

            if (trainer is null)
                return null;

            return _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            // Business rule: the trainer must be at least 16 years old
            var minDateOfBirth = DateTime.Today.AddYears(-16);
            if (model.DateOfBirth > minDateOfBirth)
                return false;

            // Business rule: email and phone must be unique
            if (await _trainerRepository.IsEmailUsedAsync(model.Email, null, ct) ||
                await _trainerRepository.IsPhoneUsedAsync(model.Phone, null, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            trainer.CreatedAt = DateTime.Now;
            trainer.HireDate = DateTime.Now;       // the hire date is today

            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);

            if (trainer is null)
                return null;

            return _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            // tracking: true, because this entity is about to be updated and saved
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id, tracking: true, ct);

            if (trainer is null)
                return false;

            if (await _trainerRepository.IsEmailUsedAsync(model.Email, id, ct) ||
                await _trainerRepository.IsPhoneUsedAsync(model.Phone, id, ct))
                return false;

            _mapper.Map(model, trainer);           // email, phone, specialty, address only
            trainer.UpdatedAt = DateTime.Now;

            return await _trainerRepository.UpdateAsync(trainer, ct) > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id, tracking: true, ct);

            if (trainer is null)
                return false;

            // Business rule: a trainer who has sessions on record can't be deleted
            if (await _trainerRepository.HasSessionsAsync(id, ct))
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}
