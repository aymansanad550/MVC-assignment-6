using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories.Classes;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;

        public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllWithTrainerAsync(ct);
            return sessions.Select(Map).ToList();
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(id, ct);
            return session is null ? null : Map(session);
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);

            // only a session that has not started yet can be changed
            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return new UpdateSessionViewModel
            {
                Id = session.Id,
                Description = session.Description,
                TrainerId = session.TrainerId,
                StartDate = session.StartDate,
                EndDate = session.EndDate
            };
        }

        public async Task<string?> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var error = await ValidateAsync(model.TrainerId, model.Capacity, model.StartDate, model.EndDate, null, ct);
            if (error is not null)
                return error;

            var session = new Session
            {
                Name = model.Description,
                Description = model.Description,
                Capacity = model.Capacity,
                TrainerId = model.TrainerId,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                CreatedAt = DateTime.Now
            };

            return await _sessionRepository.AddAsync(session, ct) > 0 ? null : "Could not save the session. Please try again.";
        }

        public async Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);

            if (session is null)
                return "This session no longer exists.";

            if (session.StartDate <= DateTime.Now)
                return "This session has already started, so it can't be edited.";

            // capacity is not edited here, so it is validated against what the session already has
            var error = await ValidateAsync(model.TrainerId, session.Capacity, model.StartDate, model.EndDate, id, ct);
            if (error is not null)
                return error;

            session.Name = model.Description;
            session.Description = model.Description;
            session.TrainerId = model.TrainerId;
            session.StartDate = model.StartDate;
            session.EndDate = model.EndDate;
            session.UpdatedAt = DateTime.Now;

            return await _sessionRepository.UpdateAsync(session, ct) > 0 ? null : "Could not save the session. Please try again.";
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);

            if (session is null)
                return false;

            // Session 06 task: only a session that is not ongoing can be deleted
            // (an upcoming or a completed one can, a session running right now can't).
            var status = GetStatus(session.StartDate, session.EndDate);
            if (status == "Ongoing")
                return false;

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }

        private async Task<string?> ValidateAsync(int trainerId, int capacity, DateTime start, DateTime end, int? excludeId, CancellationToken ct)
        {
            if (capacity < 1 || capacity > 25)
                return "Capacity must be between 1 and 25 people.";

            if (start <= DateTime.Now)
                return "Start date must be in the future.";

            if (end <= start)
                return "End date must be after the start date.";

            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            if (trainer is null)
                return "Choose a trainer that exists.";

            if (await _sessionRepository.AnyForTrainerInRangeAsync(trainerId, start, end, excludeId, ct))
                return "This trainer already has a session at that time.";

            return null;
        }

        private static SessionViewModel Map(Session session) => new()
        {
            Id = session.Id,
            Description = session.Description,
            TrainerName = session.Trainer?.Name ?? string.Empty,
            Capacity = session.Capacity,
            StartDate = session.StartDate,
            EndDate = session.EndDate,
            Status = GetStatus(session.StartDate, session.EndDate)
        };

        // Calculated, never stored in the database
        public static string GetStatus(DateTime start, DateTime end)
        {
            var now = DateTime.Now;
            if (now < start) return "Upcoming";
            if (now <= end) return "Ongoing";
            return "Completed";
        }
    }
}
