namespace Performance_Management.ViewModels.EvidenceVMs
{
    public class EvidenceViewModel
    {
        public string? EvidenceComment { get; set; }
        public IFormFile? EvidenceAttachment { get; set; }
        public bool EvidenceIsFailureRelated { get; set; }
        public string? EvidenceFailureType { get; set; }
        public int KpiId { get; set; }
    }
}
