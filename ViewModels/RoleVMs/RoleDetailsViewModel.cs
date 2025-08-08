using Performance_Management.ViewModels.UserVMs;

namespace Performance_Management.ViewModels.RoleVMs
{
    public class RoleDetailsViewModel
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public List<PermissionViewModel> Permissions { get; set; } = new List<PermissionViewModel>();
        public List<UserIndexViewModel> Users { get; set; } = new List<UserIndexViewModel>();
    }
}
