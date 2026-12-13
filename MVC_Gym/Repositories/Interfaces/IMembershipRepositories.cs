using MVC_Gym.Entities;
using System.Linq.Expressions;

namespace MVC_Gym.Repositories.Interfaces
{
    public interface IMembershipRepositories
    {
        Task<IEnumerable<Membership>> GetAllActiveOrUpcomingAsync(CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
        Task<Membership?> FirstOrDefaultAsync(Expression<Func<Membership, bool>> predicate, bool flagtracking = false, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default);
        Task<int> AddAsync(Membership membership, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Membership membership, CancellationToken ct = default);
    }
}
