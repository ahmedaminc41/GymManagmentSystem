using GymManagmentSystemG06.Entities;
using GymManagmentSystemG06.Repositories.Interfaces;
using GymManagmentSystemG06.Services.Interfaces;
using GymManagmentSystemG06.ViewModel.Member;

namespace GymManagmentSystemG06.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository=memberRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {

            // Check Email
            if (await _memberRepository.AnyAsync(M => M.Email == createMember.Email) || await _memberRepository.AnyAsync(M => M.Phone == createMember.Phone)) return false;
            // Check Phone

            var member = new Member()
            {
             Name = createMember.Name,
             Email = createMember.Email,
             Phone = createMember.Phone,
             DateOfBirth = createMember.DateOfBirth,
             Gender = createMember.Gender,
             Address = new Address() { BuildingNumber = createMember.BuildingNumber, City = createMember.City, Street = createMember.Street}

            };

            return await _memberRepository.AddAsync(member, ct) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            var memberViewModels = members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name= M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });

            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null) return null;

            var memberViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                DateOfBirth = member.DateOfBirth.ToString(),
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            };

            return memberViewModel;
        }
    }
}
