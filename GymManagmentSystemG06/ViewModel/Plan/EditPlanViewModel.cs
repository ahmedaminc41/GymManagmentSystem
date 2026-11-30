using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystemG06.ViewModel.Plan
{
    public class EditPlanViewModel
    {

        [Display(Name = "Plan")]
        public string PlanName { get; set; }

        [Required(ErrorMessage = "Description is required !")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Description Length Must Be Between 5 And 1000 chars")]
        public string Description { get; set; }

        [Required(ErrorMessage = "DurationDays is required")]
        [Range(1, 365, ErrorMessage = "DurationDays Must Be Between 1 And 365")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is required ")]
        [Range(0.01, 100000, ErrorMessage = "Price Must Be Greater Than 0")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

    }
}
