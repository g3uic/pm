using Performance_Management.Helpers;
using Performance_Management.Models;

namespace Performance_Management.ViewModels.KpiVMs
{
    public class KpiIndexViewModel
    {
        public SubGoal SubGoal { get; set; }
        public List<Kpi> Kpis { get; set; }
        public List<SubGoal> SubGoals { get; set; }
        public PaginatedList<SubGoal> AllSubGoals { get; set; }
    }
}
