using Performance_Management.Models;
using System.ComponentModel.DataAnnotations;

namespace Performance_Management.ViewModels.DepartmentVMs
{
    public class DepartmentEditViewModel
    {
        public int DEPT_ID { get; set; }

        [Required(ErrorMessage = "اسم القسم مطلوب")]
        [StringLength(150, ErrorMessage = "اسم القسم يجب ألا يتجاوز 150 حرفًا")]
        public string DEPT_NAME { get; set; }

        [Required(ErrorMessage = "رئيس القسم مطلوب")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب اختيار رئيس قسم صالح")]
        public int USER_ID { get; set; }

        [Required(ErrorMessage = "مكتب النائب مطلوب")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب اختيار مكتب نائب صالح")]
        public int DEPTOFF_ID { get; set; }

        public List<User> AvailableUsers { get; set; } = new List<User>();
        public List<DeputyOffice> Offices { get; set; } = new List<DeputyOffice>();
    }
}
