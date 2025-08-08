namespace Performance_Management.ViewModels.RoleVMs
{
    public class RoleIndexViewModel
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int UserCount { get; set; }
        public int PermissionCount { get; set; }
        public List<PermissionViewModel> Permissions { get; set; } = new List<PermissionViewModel>();
    }
}
