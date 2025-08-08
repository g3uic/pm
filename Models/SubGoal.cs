using System;
using System.Collections.Generic;

namespace Performance_Management.Models;

public partial class SubGoal
{
    public int SubgoalId { get; set; }

    public string? SubgoalTitle { get; set; }

    public int? SubgoalNumber { get; set; }

    public DateOnly? SubgoalDueDate { get; set; }

    public int? DeptId { get; set; }

    public int? DeputygoalId { get; set; }

    public virtual Department? Dept { get; set; }

    public virtual DeputyGoal? Deputygoal { get; set; }

    public virtual ICollection<Kpi> Kpis { get; set; } = new List<Kpi>();
}
