using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan Name")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Description is Requied")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description Must Be Between 5 and 200")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "DurationDay is Requird")]
        [Range(1, 365, ErrorMessage = "DurationDays Must Be Between 1 and 365")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is Requird")]
        [Range(0.1, 1000, ErrorMessage = "Price Must Be Greater Than 0")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
    }
}
