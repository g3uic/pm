using Microsoft.AspNetCore.Mvc.Rendering;
using Performance_Management.ApplicationDbContext;
using System.ComponentModel.DataAnnotations;

namespace Performance_Management.ViewModels.UserVMs
{
    public class UserCreateViewModel : IUserFormViewModel, IValidatableObject
    {
        [Required(ErrorMessage = "الاسم الأول مطلوب")]
        [Display(Name = "الاسم الأول")]
        [StringLength(100, ErrorMessage = "يجب ألا يتجاوز الاسم الأول 100 حرف")]
        public string UserFirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "الاسم الأخير مطلوب")]
        [Display(Name = "الاسم الأخير")]
        [StringLength(100, ErrorMessage = "يجب ألا يتجاوز الاسم الأخير 100 حرف")]
        public string UserLastName { get; set; } = string.Empty;

        [Display(Name = "رقم الهاتف")]
        [StringLength(20, ErrorMessage = "يجب ألا يتجاوز رقم الهاتف 20 رقم")]
        public string UserOfficePhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        [Display(Name = "البريد الإلكتروني")]
        public string UserEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور")]
        [StringLength(255, MinimumLength = 6, ErrorMessage = "يجب أن تكون كلمة المرور 6 أحرف على الأقل")]
        public string UserPassword { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "تأكيد كلمة المرور")]
        [Compare("UserPassword", ErrorMessage = "كلمات المرور غير متطابقة")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "الدور مطلوب")]
        [Display(Name = "الدور")]
        public int RoleId { get; set; }

        [Display(Name = "اسم المكتب")]
        [StringLength(150, ErrorMessage = "يجب ألا يتجاوز اسم المكتب 150 حرف")]
        public string DeptoffName { get; set; } = string.Empty;

        [Display(Name = "الرؤية")]
        public string DeptoffVisionStatement { get; set; } = string.Empty;

        [Display(Name = "الرسالة")]
        public string DeptoffMissionStatement { get; set; } = string.Empty;

        [Display(Name = "اسم الإدارة")]
        [StringLength(150, ErrorMessage = "يجب ألا يتجاوز اسم الإدارة 150 حرف")]
        public string GdName { get; set; } = string.Empty;

        [Display(Name = "الرؤية")]
        public string GdVisionStatement { get; set; } = string.Empty;

        [Display(Name = "الرسالة")]
        public string GdMissionStatement { get; set; } = string.Empty;

        public SelectList? Roles { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var dbContext = validationContext.GetService<PM_DbContext>();
            if (dbContext != null && RoleId > 0)
            {
                var role = dbContext.Roles.Find(RoleId);
                if (role != null)
                {
                    if (role.RoleName == "Deputy" && string.IsNullOrWhiteSpace(DeptoffName))
                    {
                        yield return new ValidationResult("اسم المكتب مطلوب", new[] { nameof(DeptoffName) });
                    }
                    else if (role.RoleName == "General Director" && string.IsNullOrWhiteSpace(GdName))
                    {
                        yield return new ValidationResult("اسم الإدارة العامة مطلوب", new[] { nameof(GdName) });
                    }
                }
            }
        }
    }
}