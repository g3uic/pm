using System;
using System.Collections.Generic;

namespace Performance_Management.Models;

public partial class Kpi
{
    public int KpiId { get; set; }

    public string? KpiTitle { get; set; }

    public double? KpiTargetValue { get; set; }

    public DateOnly? KpiDueDate { get; set; }

    public double? KpiActualValue { get; set; }

    public string? KpiProject { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? SubgoalId { get; set; }

    public virtual ICollection<Evidence> Evidences { get; set; } = new List<Evidence>();

    public virtual SubGoal? Subgoal { get; set; }
}
