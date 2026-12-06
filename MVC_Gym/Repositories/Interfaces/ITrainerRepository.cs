using MVC_Gym.Entities;
using System.Linq.Expressions;

namespace MVC_Gym.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Traineer>> GetAllAsync(CancellationToken ct = default);
        Task<Traineer?> FirstOrDefaultAsync(Expression<Func<Traineer, bool>> predicate, bool flagtracking = false, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Traineer, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Traineer trainer, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Traineer trainer, CancellationToken ct = default);
    }
}
