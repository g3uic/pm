using System;
using System.Collections.Generic;

namespace Performance_Management.Models;

public partial class Evidence
{
    public int EvidenceId { get; set; }

    public string? EvidenceComment { get; set; }

    public string? EvidenceAttachment { get; set; }

    public DateTime? EvidenceUploadDate { get; set; }

    public bool? EvidenceIsFailureRelated { get; set; }

    public string? EvidenceFailureType { get; set; }

    public int? KpiId { get; set; }

    public int? UserId { get; set; }

    public virtual Kpi? Kpi { get; set; }

    public virtual User? User { get; set; }
}
