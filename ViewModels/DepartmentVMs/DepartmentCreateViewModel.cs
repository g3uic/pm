using Performance_Management.Models;
using System.ComponentModel.DataAnnotations;

namespace Performance_Management.ViewModels.DepartmentVMs
{
    public class DepartmentCreateViewModel
    {
        [Required(ErrorMessage = "اسم القسم مطلوب")]
        [StringLength(150, ErrorMessage = "اسم القسم يجب ألا يتجاوز 150 حرفًا")]
        public string DEPT_NAME { get; set; }

        // Remove validation attributes - handle validation in controller
        public int? USER_ID { get; set; }

        // Remove validation attributes - handle validation in controller  
        public int? DEPTOFF_ID { get; set; }

        public List<User> AvailableUsers { get; set; } = new List<User>();
        public List<DeputyOffice> Offices { get; set; } = new List<DeputyOffice>();
    }
}
