using Performance_Management.Valiodations;
using System.ComponentModel.DataAnnotations;

namespace Performance_Management.ViewModels.KpiVMs
{
    // ViewModels/KpiViewModel.cs
    public class KpiViewModel
    {
        public int KpiId { get; set; }
        [Required]
        [StringLength(150)]
        public string KpiTitle { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public double KpiTargetValue { get; set; } // Changed to double

        [Range(0, double.MaxValue)]
        public double? KpiActualValue { get; set; } // Changed to double?

        [DataType(DataType.Date)]
        [FutureDate(ErrorMessage = "Due date must be today or in the future")]
        public DateTime? KpiDueDate { get; set; } // Keep as DateTime?

        [StringLength(255)]
        public string KpiProject { get; set; }

        public int SubgoalId { get; set; }
    }
}
