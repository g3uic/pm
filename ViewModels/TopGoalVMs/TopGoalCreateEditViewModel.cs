using System.ComponentModel.DataAnnotations;

namespace Performance_Management.ViewModels.TopGoalVMs
{
    public class TopGoalCreateEditViewModel
    {
        public int? TopgoalId { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "يجب أن يكون العنوان بين 3 و 150 حرف")]
        public string TopgoalTitle { get; set; }

        [Required(ErrorMessage = "الرقم مطلوب")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب أن يكون الرقم موجب")]
        public int TopgoalNumber { get; set; }

        [Required(ErrorMessage = "تاريخ الاستحقاق مطلوب")]
        [DataType(DataType.Date)]
        [Display(Name = "تاريخ الاستحقاق")]
        public DateTime TopgoalDueDate { get; set; }

        [Required(ErrorMessage = "الإدارة العامة مطلوبة")]
        [Display(Name = "الإدارة العامة")]
        public int GdId { get; set; }
    }
}
