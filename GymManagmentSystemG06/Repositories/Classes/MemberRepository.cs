using GymManagmentSystemG06.Contexts;
using GymManagmentSystemG06.Entities;
using GymManagmentSystemG06.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystemG06.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext=dbContext;
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.FindAsync(id, ct);
        }


        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
