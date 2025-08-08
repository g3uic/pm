using Performance_Management.Models;

namespace Performance_Management.ViewModels.DashboardVMs
{
    public class HeadDepartmentViewModel
    {
        public List<SubGoalPercentage> SubGoalPercentages { get; set; }
        public List<SubGoal> SubGoals { get; set; }
        public SubGoal SelectedSubGoal { get; set; }
        public List<Kpi> Kpis { get; set; }
        public int Percentage { get; set; }
        public Department Department { get; set; }
    }

}
