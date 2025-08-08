using Performance_Management.Helpers;
using Performance_Management.Models;

namespace Performance_Management.ViewModels.DeputyGoalVMs
{
    public class DeputyGoalIndexViewModel
    {
        public PaginatedList<DeputyGoal> DeputyGoals { get; set; }
        public bool IsAdmin { get; set; }
    }
}
