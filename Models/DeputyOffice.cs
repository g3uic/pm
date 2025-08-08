using System;
using System.Collections.Generic;

namespace Performance_Management.Models;

public partial class DeputyOffice
{
    public int DeptoffId { get; set; }

    public string? DeptoffName { get; set; }

    public string? DeptoffVisionStatement { get; set; }

    public string? DeptoffMissionStatement { get; set; }

    public int? GdId { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual ICollection<DeputyGoal> DeputyGoals { get; set; } = new List<DeputyGoal>();

    public virtual GeneralDirectorate? Gd { get; set; }

    public virtual User? User { get; set; }
}
