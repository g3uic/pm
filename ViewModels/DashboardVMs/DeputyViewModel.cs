using Performance_Management.Models;

namespace Performance_Management.ViewModels.DashboardVMs
{
    public class DeputyViewModel
    {
        public List<DeputyGoal> DeputyGoals { get; set; }
        public List<GoalSummary> Summary { get; set; }
        public DeputyOffice DbOffice { get; set; }
        public bool ShowAll { get; set; }
        public List<DepartmentStat> DepartmentStats { get; set; }
    }
}
