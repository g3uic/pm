using System.ComponentModel.DataAnnotations;

namespace Performance_Management.ViewModels.SubGoalVMs
{
    public class SubGoalCreateEditViewModel
    {
        public int? SubgoalId { get; set; }

        [Required(ErrorMessage = "عنوان الهدف الفرعي مطلوب")]
        [StringLength(150, ErrorMessage = "يجب ألا يتجاوز العنوان 150 حرفاً")]
        [Display(Name = "عنوان الهدف الفرعي")]
        public string SubgoalTitle { get; set; }

        [Required(ErrorMessage = "رقم الهدف الفرعي مطلوب")]
        [Display(Name = "رقم الهدف الفرعي")]
        public int SubgoalNumber { get; set; }

        [Required(ErrorMessage = "تاريخ الاستحقاق مطلوب")]
        [DataType(DataType.Date)]
        [Display(Name = "تاريخ الاستحقاق")]
        public DateTime SubgoalDueDate { get; set; }

        [Required(ErrorMessage = "هدف النائب مطلوب")]
        [Display(Name = "هدف النائب")]
        public int DeputygoalId { get; set; }

        [Required(ErrorMessage = "القسم مطلوب")]
        [Display(Name = "القسم")]
        public int DeptId { get; set; }
    }
}
