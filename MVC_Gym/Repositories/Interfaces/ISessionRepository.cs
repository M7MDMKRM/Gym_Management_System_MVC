using MVC_Gym.Entities;
using System.Linq.Expressions;

namespace MVC_Gym.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Seasion, bool>> predicate, CancellationToken ct = default);
    }
}
