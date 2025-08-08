using Performance_Management.Models;

namespace Performance_Management.ViewModels.TopGoalVMs
{
    public class TopGoalIndexViewModel
    {
        public int TopgoalId { get; set; }
        public string TopgoalTitle { get; set; }
        public int TopgoalNumber { get; set; }
        public DateTime TopgoalDueDate { get; set; }
        public string GeneralDirectorateName { get; set; }
    }
}
