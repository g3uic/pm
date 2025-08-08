using Microsoft.AspNetCore.Mvc.Rendering;

namespace Performance_Management.ViewModels.UserVMs
{
    public interface IUserFormViewModel
    {
        string UserFirstName { get; set; }
        string UserLastName { get; set; }
        string UserEmail { get; set; }
        string UserOfficePhone { get; set; }
        string UserPassword { get; set; }
        string ConfirmPassword { get; set; }
        int RoleId { get; set; }
        SelectList? Roles { get; set; }
        string DeptoffName { get; set; }
        string DeptoffVisionStatement { get; set; }
        string DeptoffMissionStatement { get; set; }
        string GdName { get; set; }
        string GdVisionStatement { get; set; }
        string GdMissionStatement { get; set; }
    }
}
