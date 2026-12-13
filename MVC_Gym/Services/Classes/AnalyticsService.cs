using GymManagementG04.Repositories.Interfaces;
using MVC_Gym.Entities;
using MVC_Gym.Services.Interfaces;
using MVC_Gym.ViewModels;

namespace MVC_Gym.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepo;
        private readonly IGenericRepository<Traineer> _trainerRepo;
        private readonly IGenericRepository<Plan> _planRepo;
        private readonly IGenericRepository<Seasion> _sessionRepo;
        private readonly IGenericRepository<Membership> _membershipRepo;

        public AnalyticsService(
            IGenericRepository<Member> memberRepo,
            IGenericRepository<Traineer> trainerRepo,
            IGenericRepository<Plan> planRepo,
            IGenericRepository<Seasion> sessionRepo,
            IGenericRepository<Membership> membershipRepo)
        {
            _memberRepo = memberRepo;
            _trainerRepo = trainerRepo;
            _planRepo = planRepo;
            _sessionRepo = sessionRepo;
            _membershipRepo = membershipRepo;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepo.CountAsync(ct: ct),
                ActiveMembers = await _membershipRepo.CountAsync(M => M.CreatedAt <= now && M.EndDate > now, ct),
                TotalTrainers = await _trainerRepo.CountAsync(ct: ct),
                ActivePlans = await _planRepo.CountAsync(P => P.IsActive, ct),
                UpcomingSessions = await _sessionRepo.CountAsync(S => S.StartDate > now, ct),
                OngoingSessions = await _sessionRepo.CountAsync(S => S.StartDate <= now && S.EndDate >= now, ct),
                CompletedSessions = await _sessionRepo.CountAsync(S => S.EndDate < now, ct)
            };
        }
    }
}
