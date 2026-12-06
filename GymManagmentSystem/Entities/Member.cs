namespace GymManagmentSystem.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public ICollection<MemberShip> memberShips { get; set; } = new HashSet<MemberShip>();
    }
}
