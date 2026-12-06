using Microsoft.EntityFrameworkCore;
using MVC_Gym.Contexts;
using MVC_Gym.Entities;
using MVC_Gym.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Gym.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Traineer>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Traineer?> FirstOrDefaultAsync(Expression<Func<Traineer, bool>> predicate, bool flagtracking = false, CancellationToken ct = default)
        {
            return await (flagtracking
                ? _dbContext.Trainers.FirstOrDefaultAsync(predicate, ct)
                : _dbContext.Trainers.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<bool> AnyAsync(Expression<Func<Traineer, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AnyAsync(predicate, ct);
        }

        public async Task<int> AddAsync(Traineer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Add(trainer);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Traineer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Remove(trainer);
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
