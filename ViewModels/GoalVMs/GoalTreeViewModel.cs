using System.Collections.Generic;

namespace Performance_Management.ViewModels.GoalVMs
{
    public class GoalTreeViewModel
    {
        public List<TopGoalNode> TopGoals { get; set; } = new List<TopGoalNode>();
        public PaginationInfo Pagination { get; set; } = new PaginationInfo();

        public class TopGoalNode
        {
            public int TopgoalId { get; set; }
            public string TopgoalTitle { get; set; } = string.Empty;
            public int TopgoalNumber { get; set; }
            public string GeneralDirectorateName { get; set; } = string.Empty;
            public List<DeputyGoalNode> DeputyGoals { get; set; } = new List<DeputyGoalNode>();
        }

        public class DeputyGoalNode
        {
            public int DeputygoalId { get; set; }
            public string DeputygoalTitle { get; set; } = string.Empty;
            public string DeputyOfficeName { get; set; } = string.Empty;
            public List<SubGoalNode> SubGoals { get; set; } = new List<SubGoalNode>();
        }

        public class SubGoalNode
        {
            public int SubgoalId { get; set; }
            public string SubgoalTitle { get; set; } = string.Empty;
            public string DepartmentName { get; set; } = string.Empty;
        }

        public class PaginationInfo
        {
            public int CurrentPage { get; set; }
            public int TotalPages { get; set; }
            public int PageSize { get; set; }
            public int TotalItems { get; set; }
            public bool HasPreviousPage { get; set; }
            public bool HasNextPage { get; set; }
        }
    }
}