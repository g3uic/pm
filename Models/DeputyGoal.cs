using System;
using System.Collections.Generic;

namespace Performance_Management.Models;

public partial class DeputyGoal
{
    public int DeputygoalId { get; set; }

    public string? DeputygoalTitle { get; set; }

    public int? DeputygoalNumber { get; set; }

    public DateOnly? DeputygoalDueDate { get; set; }

    public int? TopgoalId { get; set; }

    public int? DeptoffId { get; set; }

    public virtual DeputyOffice? Deptoff { get; set; }

    public virtual ICollection<SubGoal> SubGoals { get; set; } = new List<SubGoal>();

    public virtual TopGoal? Topgoal { get; set; }
}
