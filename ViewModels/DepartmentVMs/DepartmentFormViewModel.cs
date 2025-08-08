using Performance_Management.Models;
using System.ComponentModel.DataAnnotations;

namespace Performance_Management.ViewModels.DepartmentVMs
{
    public class DepartmentFormViewModel
    {
        public int DEPT_ID { get; set; }

        [Required(ErrorMessage = "اسم القسم مطلوب")]
        [StringLength(150, ErrorMessage = "اسم القسم يجب ألا يتجاوز 150 حرفًا")]
        public string DEPT_NAME { get; set; }

        [Required(ErrorMessage = "يجب اختيار رئيس قسم صالح")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب اختيار رئيس قسم صالح")]
        public int? USER_ID { get; set; }

        [Required(ErrorMessage = "يجب اختيار مكتب نائب صالح")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب اختيار مكتب نائب صالح")]
        public int? DEPTOFF_ID { get; set; }

        public List<User> AvailableUsers { get; set; } = new List<User>();
        public List<DeputyOffice> Offices { get; set; } = new List<DeputyOffice>();

        // Conversion method from CreateViewModel
        public static DepartmentFormViewModel FromCreateViewModel(DepartmentCreateViewModel createViewModel)
        {
            return new DepartmentFormViewModel
            {
                DEPT_NAME = createViewModel.DEPT_NAME,
                USER_ID = createViewModel.USER_ID,
                DEPTOFF_ID = createViewModel.DEPTOFF_ID,
                AvailableUsers = createViewModel.AvailableUsers ?? new List<User>(),
                Offices = createViewModel.Offices ?? new List<DeputyOffice>()
            };
        }

        // Conversion method from EditViewModel
        public static DepartmentFormViewModel FromEditViewModel(DepartmentEditViewModel editViewModel)
        {
            return new DepartmentFormViewModel
            {
                DEPT_ID = editViewModel.DEPT_ID,
                DEPT_NAME = editViewModel.DEPT_NAME,
                USER_ID = editViewModel.USER_ID,
                DEPTOFF_ID = editViewModel.DEPTOFF_ID,
                AvailableUsers = editViewModel.AvailableUsers ?? new List<User>(),
                Offices = editViewModel.Offices ?? new List<DeputyOffice>()
            };
        }
    }
}
