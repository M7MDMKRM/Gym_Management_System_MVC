using AutoMapper;
using GymManagementG04.Repositories.Interfaces;
using MVC_Gym.Entities;
using MVC_Gym.Repositories.Entites;
using MVC_Gym.Repositories.Interfaces;
using MVC_Gym.Services.Interfaces;
using MVC_Gym.ViewModels.Memberships;

namespace MVC_Gym.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepositories _membershipRepo;
        private readonly IMemberRepository _memberRepo;
        private readonly IPlanRepositorie _planRepo;
        private readonly IMapper _mapper;

        public MembershipService(
            IMembershipRepositories membershipRepo,
            IMemberRepository memberRepo,
            IPlanRepositorie planRepo,
            IMapper mapper)
        {
            _membershipRepo = membershipRepo;
            _memberRepo = memberRepo;
            _planRepo = planRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepo.GetAllActiveOrUpcomingAsync(ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(P => P.IsActive, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var memberExists = await _memberRepo.AnyAsync(M => M.Id == model.MemberId, ct);
            if (!memberExists)
                return false;

            var plan = await _planRepo.GetByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;

            var requestedStartDate = model.StartDate ?? DateTime.Now;
            var latestEndDate = await _membershipRepo.GetLatestEndDateAsync(model.MemberId, DateTime.Now, ct);
            var startDate = latestEndDate.HasValue && latestEndDate.Value > requestedStartDate
                ? latestEndDate.Value
                : requestedStartDate;

            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                CreatedAt = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await _membershipRepo.AddAsync(membership, ct) > 0;
        }

        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var membership = await _membershipRepo.FirstOrDefaultAsync(M => M.Id == id && M.EndDate > DateTime.Now, true, ct);
            if (membership is null)
                return false;

            if (membership.CreatedAt > DateTime.Now)
            {
                return await _membershipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await _membershipRepo.UpdateAsync(ct) > 0;
            }
        }
    }
}
