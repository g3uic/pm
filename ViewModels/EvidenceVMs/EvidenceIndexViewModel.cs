using Performance_Management.Helpers;
using Performance_Management.Models;

namespace Performance_Management.ViewModels.EvidenceVMs
{
    public class EvidenceIndexViewModel
    {
        public PaginatedList<Evidence> Evidences { get; set; }
        public IEnumerable<Kpi> Kpis { get; set; }
        public IEnumerable<SubGoal> SubGoals { get; set; }
        public int? KPI_ID { get; set; }
        public int? SUBGOAL_ID { get; set; }
        public int? USER_ID { get; set; }
        public bool? EVIDENCE_IS_FAILURE_RELATED { get; set; }
        public string? date_from { get; set; }
        public string? date_to { get; set; }
    }
}
