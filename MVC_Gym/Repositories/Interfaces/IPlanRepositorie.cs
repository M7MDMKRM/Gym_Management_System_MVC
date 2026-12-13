using MVC_Gym.Entities;
using System.Linq.Expressions;

namespace MVC_Gym.Repositories.Entites;
    public interface IPlanRepositorie
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate = null, CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync( CancellationToken ct = default);





}

