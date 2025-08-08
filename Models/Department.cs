using System;
using System.Collections.Generic;

namespace Performance_Management.Models;

public partial class Department
{
    public int DeptId { get; set; }

    public string? DeptName { get; set; }

    public int? UserId { get; set; }

    public int? DeptoffId { get; set; }

    public virtual DeputyOffice? Deptoff { get; set; }

    public virtual ICollection<SubGoal> SubGoals { get; set; } = new List<SubGoal>();

    public virtual User? User { get; set; }
}
