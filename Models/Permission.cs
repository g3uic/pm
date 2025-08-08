using System;
using System.Collections.Generic;

namespace Performance_Management.Models;

public partial class Permission
{
    public int PerId { get; set; }

    public string? PerName { get; set; }

    public string? PerDescription { get; set; }

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
