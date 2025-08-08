using Performance_Management.Models;
using Performance_Management.ViewModels.DashboardVMs;

namespace Performance_Management.ViewModels
{
    public class GeneralDirectorViewModel
    {
        public List<GoalSummary> Summary { get; set; }
        public int AveragePercentage { get; set; }
        public bool HasUnlinkedGoals { get; set; }
        public List<DepartmentStat> DeputyStats { get; set; }
        public GeneralDirectorate Gd { get; set; }
    }

}
