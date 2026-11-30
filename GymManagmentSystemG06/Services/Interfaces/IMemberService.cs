using GymManagmentSystemG06.ViewModel.Member;

namespace GymManagmentSystemG06.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default);

    }
}
