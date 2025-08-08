using Performance_Management.Helpers;
using Performance_Management.Models;

namespace Performance_Management.ViewModels.DepartmentVMs
{
    public class DepartmentIndexViewModel
    {
        public PaginatedList<Department> Departments { get; set; } = new PaginatedList<Department>(new List<Department>(), 0, 1, 10);
    }
}
