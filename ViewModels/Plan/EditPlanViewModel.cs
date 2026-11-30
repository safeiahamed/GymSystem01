using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Required(ErrorMessage ="Description is Required")]
        public string Description { get; set; }
        [Display(Name="Price (EGP)")]
        public decimal Price { get; set; }
        [Range(1,365)]
        public int DurationDays { get; set; }
    }
}
