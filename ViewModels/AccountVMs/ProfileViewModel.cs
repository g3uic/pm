using System.ComponentModel.DataAnnotations;

namespace Performance_Management.ViewModels.AccountVMs
{
    public class ProfileViewModel
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        public string UserFirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        public string UserLastName { get; set; }

        [Display(Name = "Office Phone")]
        public string UserOfficePhone { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email")]
        public string UserEmail { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string UserPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm New Password")]
        [Compare("UserPassword", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        // Deputy Office fields
        [Display(Name = "Deputy Office Name")]
        public string DeptoffName { get; set; }

        [Display(Name = "Vision Statement")]
        public string DeptoffVisionStatement { get; set; }

        [Display(Name = "Mission Statement")]
        public string DeptoffMissionStatement { get; set; }

        // General Directorate fields
        [Display(Name = "Directorate Name")]
        public string GdName { get; set; }

        [Display(Name = "Vision Statement")]
        public string GdVisionStatement { get; set; }

        [Display(Name = "Mission Statement")]
        public string GdMissionStatement { get; set; }
    }
}
