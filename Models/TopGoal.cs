using System;
using System.Collections.Generic;

namespace Performance_Management.Models;

public partial class TopGoal
{
    public int TopgoalId { get; set; }

    public string? TopgoalTitle { get; set; }

    public int? TopgoalNumber { get; set; }

    public DateOnly? TopgoalDueDate { get; set; }

    public int? GdId { get; set; }

    public virtual ICollection<DeputyGoal> DeputyGoals { get; set; } = new List<DeputyGoal>();

    public virtual GeneralDirectorate? Gd { get; set; }
}
