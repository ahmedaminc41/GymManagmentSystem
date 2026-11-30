using GymManagmentSystemG06.Entities.Enums;

namespace GymManagmentSystemG06.Entities
{
    public class Trainer : GymUser
    {
        // TODO: CreateAt --> HireDate
        public Speciality Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; }
    }
}
