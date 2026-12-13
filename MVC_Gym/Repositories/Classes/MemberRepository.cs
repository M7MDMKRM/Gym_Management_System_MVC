using GymManagementG04.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using MVC_Gym.Contexts;
using MVC_Gym.Entities;
using System.Linq.Expressions;

namespace GymManagementG04.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                            .Include(M => M.Memberships
                                    .Where(Mb => Mb.EndDate > DateTime.Now)
                                    .OrderBy(Mb => Mb.CreatedAt)
                                    .Take(1))
                            .ThenInclude(Mb => Mb.Plan)
                            .FirstOrDefaultAsync(M => M.Id == id, ct);
        }

        public async Task<string?> GetPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Where(M => M.Id == id)
                .Select(M => M.Photo)
                .FirstOrDefaultAsync(ct);
        }
    }
}