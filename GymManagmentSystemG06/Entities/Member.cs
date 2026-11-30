using GymManagmentSystemG06.Entities.Enums;

namespace GymManagmentSystemG06.Entities
{
    public class Member : GymUser
    {
        // TODO: CreateAt --> JoinDate
        public string? Photo { get; set; }

        public ICollection<Membership> Plans { get; set; }
    }
}
