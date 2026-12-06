using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.Entities
{
    public class Plan : BaseClass
    {
        
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<MemberShip> memberShips = new HashSet<MemberShip>();
    }
}
