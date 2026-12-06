using GymManagmentSystem.Entities;

namespace GymManagmentSystem.ViewModels.MemberViewModels
{
    public class MemberDetailsViewModel :MemberViewModel
    {
        public string DateBirth { get; set; } = default!;
        public string Address { get; set; }
        public string? PlanName { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }
        public string? MemberShipStatus { get; set; }

    }
}
