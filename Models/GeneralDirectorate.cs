using System;
using System.Collections.Generic;

namespace Performance_Management.Models;

public partial class GeneralDirectorate
{
    public int GdId { get; set; }

    public string? GdName { get; set; }

    public string? GdVisionStatement { get; set; }

    public string? GdMissionStatement { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<DeputyOffice> DeputyOffices { get; set; } = new List<DeputyOffice>();

    public virtual ICollection<TopGoal> TopGoals { get; set; } = new List<TopGoal>();

    public virtual User? User { get; set; }
}
