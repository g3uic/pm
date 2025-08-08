using Microsoft.AspNetCore.Mvc;
using Performance_Management.Models;
using Performance_Management.Valiodations;
using System.ComponentModel.DataAnnotations;

namespace Performance_Management.ViewModels.DeputyGoalVMs
{
    public class DeputyGoalViewModel
    {
        public int DeputyGoalId { get; set; }

        [Required(ErrorMessage = "عنوان هدف النائب مطلوب")]
        [StringLength(255, ErrorMessage = "العنوان يجب ألا يتجاوز 255 حرف")]
        public string DeputyGoalTitle { get; set; }

        [Required(ErrorMessage = "رقم هدف النائب مطلوب")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب أن يكون الرقم أكبر من 0")]
        public int DeputyGoalNumber { get; set; }

        [Required(ErrorMessage = "تاريخ الاستحقاق مطلوب")]
        [DataType(DataType.Date)]
        [Display(Name = "تاريخ الاستحقاق")]
        [FutureDate(ErrorMessage = "يجب أن يكون تاريخ الاستحقاق في المستقبل أو اليوم")]
        public DateOnly DeputyGoalDueDate { get; set; }

        [Required(ErrorMessage = "الهدف الإستراتيجي مطلوب")]
        [Display(Name = "الهدف الإستراتيجي")]
        public int TopGoalId { get; set; }

        [Required(ErrorMessage = "مكتب النائب مطلوب")]
        [Display(Name = "مكتب النائب")]
        public int DeptoffId { get; set; }

        // Remove [Required] from these as they're for dropdowns only
        public IEnumerable<TopGoal> TopGoals { get; set; } = new List<TopGoal>();
        public IEnumerable<DeputyOffice> DeputyOffices { get; set; } = new List<DeputyOffice>();
    }
}
