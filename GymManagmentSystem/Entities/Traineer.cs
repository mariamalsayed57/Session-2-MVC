using GymManagmentSystem.Enums;

namespace GymManagmentSystem.Entities
{
    public class Traineer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }
        public ICollection<Session> sessions { get; set; } = new HashSet<Session>();
    }
}
