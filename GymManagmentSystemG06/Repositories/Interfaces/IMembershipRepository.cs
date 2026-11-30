using GymManagmentSystemG06.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystemG06.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
