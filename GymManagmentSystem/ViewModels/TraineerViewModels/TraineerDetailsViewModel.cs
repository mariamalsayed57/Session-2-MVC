using GymManagmentSystem.Enums;

namespace GymManagmentSystem.ViewModels.TraineerViewModels
{
    public class TraineerDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? DateBirth { get; set; } = default!;
        public string? Address { get; set; }
        public string Specialties { get; set; } = default!;
        public string? Gender { get; set; }
        public string HireDate { get; set; } = default!;
        public string Initials
        {
            get
            {
                var parts = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                return parts.Length >= 2
                    ? $"{parts[0][0]}{parts[^1][0]}".ToUpper()
                    : Name[..1].ToUpper();
            }
        }
    }
}
