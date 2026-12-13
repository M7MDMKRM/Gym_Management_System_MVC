using Microsoft.EntityFrameworkCore;
using MVC_Gym.Contexts;
using MVC_Gym.Entities;
using MVC_Gym.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Gym.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepositories
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllActiveOrUpcomingAsync(CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AsNoTracking()
                .Include(M => M.Member)
                .Include(M => M.Plan)
                .Where(M => M.EndDate > DateTime.Now)
                .ToListAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }

        public async Task<Membership?> FirstOrDefaultAsync(Expression<Func<Membership, bool>> predicate, bool flagtracking = false, CancellationToken ct = default)
        {
            return await (flagtracking
                ? _dbContext.Memberships.FirstOrDefaultAsync(predicate, ct)
                : _dbContext.Memberships.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AsNoTracking()
                .Where(M => M.MemberId == memberId && M.EndDate > dateTime)
                .Select(M => M.EndDate)
                .MaxAsync(endDate => (DateTime?)endDate, ct);
        }

        public async Task<int> AddAsync(Membership membership, CancellationToken ct = default)
        {
            _dbContext.Memberships.Add(membership);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Membership membership, CancellationToken ct = default)
        {
            _dbContext.Memberships.Remove(membership);
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}