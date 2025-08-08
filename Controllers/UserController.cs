using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Performance_Management.ApplicationDbContext;
using Performance_Management.Models;
using Performance_Management.ViewModels.UserVMs;
using System.Linq;
using System.Threading.Tasks;

namespace Performance_Management.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly PM_DbContext _context;

        public UserController(PM_DbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.DeputyOffices)
                .Include(u => u.GeneralDirectorates)
                .Select(u => new UserIndexViewModel
                {
                    UserId = u.UserId,
                    UserFirstName = u.UserFirstName ?? "",
                    UserLastName = u.UserLastName ?? "",
                    UserEmail = u.UserEmail ?? "",
                    RoleName = u.Role != null ? u.Role.RoleName ?? "" : "",
                    OfficeName = u.Role != null && u.Role.RoleName == "Deputy" ?
                        (u.DeputyOffices.Any() ? u.DeputyOffices.FirstOrDefault().DeptoffName ?? "" : "") :
                        u.Role != null && u.Role.RoleName == "General Director" ?
                        (u.GeneralDirectorates.Any() ? u.GeneralDirectorates.FirstOrDefault().GdName ?? "" : "") :
                        ""
                })
                .ToListAsync();

            return View(users);
        }

        public async Task<IActionResult> Create()
        {
            var model = new UserCreateViewModel
            {
                Roles = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "RoleName")
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            ClearConditionalValidationErrors(model);

            var selectedRole = model.RoleId > 0 ? await _context.Roles.FindAsync(model.RoleId) : null;

            if (selectedRole != null)
            {
                if (selectedRole.RoleName == "Deputy")
                {
                    model.GdName = string.Empty;
                    model.GdVisionStatement = string.Empty;
                    model.GdMissionStatement = string.Empty;

                    if (string.IsNullOrWhiteSpace(model.DeptoffName))
                    {
                        ModelState.AddModelError("DeptoffName", "اسم المكتب مطلوب");
                    }
                }
                else if (selectedRole.RoleName == "General Director")
                {
                    model.DeptoffName = string.Empty;
                    model.DeptoffVisionStatement = string.Empty;
                    model.DeptoffMissionStatement = string.Empty;

                    if (string.IsNullOrWhiteSpace(model.GdName))
                    {
                        ModelState.AddModelError("GdName", "اسم الإدارة العامة مطلوب");
                    }
                }
                else
                {
                    model.DeptoffName = string.Empty;
                    model.DeptoffVisionStatement = string.Empty;
                    model.DeptoffMissionStatement = string.Empty;
                    model.GdName = string.Empty;
                    model.GdVisionStatement = string.Empty;
                    model.GdMissionStatement = string.Empty;
                }
            }

            if (ModelState.IsValid)
            {
                if (await _context.Users.AnyAsync(u => u.UserEmail == model.UserEmail))
                {
                    ModelState.AddModelError("UserEmail", "البريد الإلكتروني موجود مسبقاً");
                    model.Roles = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "RoleName", model.RoleId);
                    return View(model);
                }

                var user = new User
                {
                    UserFirstName = model.UserFirstName,
                    UserLastName = model.UserLastName,
                    UserEmail = model.UserEmail,
                    UserOfficePhone = model.UserOfficePhone,
                    UserPassword = BCrypt.Net.BCrypt.HashPassword(model.UserPassword),
                    RoleId = model.RoleId
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                if (selectedRole?.RoleName == "Deputy" && !string.IsNullOrWhiteSpace(model.DeptoffName))
                {
                    var deputyOffice = new DeputyOffice
                    {
                        DeptoffName = model.DeptoffName,
                        DeptoffVisionStatement = model.DeptoffVisionStatement ?? string.Empty,
                        DeptoffMissionStatement = model.DeptoffMissionStatement ?? string.Empty,
                        UserId = user.UserId
                    };
                    _context.DeputyOffices.Add(deputyOffice);
                }
                else if (selectedRole?.RoleName == "General Director" && !string.IsNullOrWhiteSpace(model.GdName))
                {
                    var generalDirectorate = new GeneralDirectorate
                    {
                        GdName = model.GdName,
                        GdVisionStatement = model.GdVisionStatement ?? string.Empty,
                        GdMissionStatement = model.GdMissionStatement ?? string.Empty,
                        UserId = user.UserId
                    };
                    _context.GeneralDirectorates.Add(generalDirectorate);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "تم إنشاء المستخدم بنجاح";
                return RedirectToAction(nameof(Index));
            }

            model.Roles = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "RoleName", model.RoleId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                // Use a projection to handle NULL values at the database level
                var userData = await _context.Users
                    .Where(u => u.UserId == id)
                    .Select(u => new
                    {
                        u.UserId,
                        UserFirstName = u.UserFirstName ?? string.Empty,
                        UserLastName = u.UserLastName ?? string.Empty,
                        UserEmail = u.UserEmail ?? string.Empty,
                        UserOfficePhone = u.UserOfficePhone ?? string.Empty,
                        u.RoleId,
                        RoleName = u.Role != null ? u.Role.RoleName ?? string.Empty : string.Empty,
                        DeputyOffices = u.DeputyOffices.Select(d => new
                        {
                            DeptoffName = d.DeptoffName ?? string.Empty,
                            DeptoffVisionStatement = d.DeptoffVisionStatement ?? string.Empty,
                            DeptoffMissionStatement = d.DeptoffMissionStatement ?? string.Empty
                        }),
                        GeneralDirectorates = u.GeneralDirectorates.Select(g => new
                        {
                            GdName = g.GdName ?? string.Empty,
                            GdVisionStatement = g.GdVisionStatement ?? string.Empty,
                            GdMissionStatement = g.GdMissionStatement ?? string.Empty
                        })
                    })
                    .FirstOrDefaultAsync();

                if (userData == null)
                {
                    return NotFound();
                }

                var model = new UserEditViewModel
                {
                    UserId = userData.UserId,
                    UserFirstName = userData.UserFirstName,
                    UserLastName = userData.UserLastName,
                    UserEmail = userData.UserEmail,
                    UserOfficePhone = userData.UserOfficePhone,
                    RoleId = userData.RoleId ?? 0,
                    Roles = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "RoleName", userData.RoleId)
                };

                // Handle Deputy Office data
                if (userData.RoleName == "Deputy")
                {
                    var deputyOffice = userData.DeputyOffices.FirstOrDefault();
                    if (deputyOffice != null)
                    {
                        model.DeptoffName = deputyOffice.DeptoffName;
                        model.DeptoffVisionStatement = deputyOffice.DeptoffVisionStatement;
                        model.DeptoffMissionStatement = deputyOffice.DeptoffMissionStatement;
                    }
                }
                // Handle General Directorate data
                else if (userData.RoleName == "General Director")
                {
                    var gd = userData.GeneralDirectorates.FirstOrDefault();
                    if (gd != null)
                    {
                        model.GdName = gd.GdName;
                        model.GdVisionStatement = gd.GdVisionStatement;
                        model.GdMissionStatement = gd.GdMissionStatement;
                    }
                }

                return View(model);
            }
            catch (Exception ex)
            {
                // Log the error
                TempData["ErrorMessage"] = "حدث خطأ أثناء تحميل بيانات المستخدم. الرجاء المحاولة مرة أخرى.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserEditViewModel model)
        {
            if (id != model.UserId)
            {
                return NotFound();
            }

            ClearConditionalValidationErrors(model);

            // Remove password validation if password is not provided
            if (string.IsNullOrWhiteSpace(model.UserPassword))
            {
                ModelState.Remove("UserPassword");
                ModelState.Remove("ConfirmPassword");
                model.UserPassword = string.Empty;
                model.ConfirmPassword = string.Empty;
            }
            else
            {
                if (model.UserPassword != model.ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "كلمات المرور غير متطابقة");
                }
            }

            var selectedRole = await _context.Roles.FindAsync(model.RoleId);

            if (selectedRole?.RoleName == "Deputy" && string.IsNullOrWhiteSpace(model.DeptoffName))
            {
                ModelState.AddModelError("DeptoffName", "اسم المكتب مطلوب");
            }
            else if (selectedRole?.RoleName == "General Director" && string.IsNullOrWhiteSpace(model.GdName))
            {
                ModelState.AddModelError("GdName", "اسم الإدارة العامة مطلوب");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _context.Users.FindAsync(id);
                    if (user == null)
                    {
                        return NotFound();
                    }

                    if (user.UserEmail != model.UserEmail &&
                        await _context.Users.AnyAsync(u => u.UserEmail == model.UserEmail))
                    {
                        ModelState.AddModelError("UserEmail", "البريد الإلكتروني موجود مسبقاً");
                        model.Roles = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "RoleName", model.RoleId);
                        return View(model);
                    }

                    user.UserFirstName = model.UserFirstName;
                    user.UserLastName = model.UserLastName;
                    user.UserEmail = model.UserEmail;
                    user.UserOfficePhone = model.UserOfficePhone;
                    user.RoleId = model.RoleId;

                    if (!string.IsNullOrEmpty(model.UserPassword))
                    {
                        user.UserPassword = BCrypt.Net.BCrypt.HashPassword(model.UserPassword);
                    }

                    _context.Update(user);

                    if (selectedRole?.RoleName == "Deputy")
                    {
                        var deputyOffice = await _context.DeputyOffices.FirstOrDefaultAsync(d => d.UserId == user.UserId);
                        if (deputyOffice != null)
                        {
                            deputyOffice.DeptoffName = model.DeptoffName ?? "";
                            deputyOffice.DeptoffVisionStatement = model.DeptoffVisionStatement ?? "";
                            deputyOffice.DeptoffMissionStatement = model.DeptoffMissionStatement ?? "";
                            _context.Update(deputyOffice);
                        }
                        else
                        {
                            deputyOffice = new DeputyOffice
                            {
                                DeptoffName = model.DeptoffName ?? "",
                                DeptoffVisionStatement = model.DeptoffVisionStatement ?? "",
                                DeptoffMissionStatement = model.DeptoffMissionStatement ?? "",
                                UserId = user.UserId
                            };
                            _context.Add(deputyOffice);
                        }

                        var gd = await _context.GeneralDirectorates.FirstOrDefaultAsync(g => g.UserId == user.UserId);
                        if (gd != null)
                        {
                            _context.GeneralDirectorates.Remove(gd);
                        }
                    }
                    else if (selectedRole?.RoleName == "General Director")
                    {
                        var gd = await _context.GeneralDirectorates.FirstOrDefaultAsync(g => g.UserId == user.UserId);
                        if (gd != null)
                        {
                            gd.GdName = model.GdName ?? "";
                            gd.GdVisionStatement = model.GdVisionStatement ?? "";
                            gd.GdMissionStatement = model.GdMissionStatement ?? "";
                            _context.Update(gd);
                        }
                        else
                        {
                            gd = new GeneralDirectorate
                            {
                                GdName = model.GdName ?? "",
                                GdVisionStatement = model.GdVisionStatement ?? "",
                                GdMissionStatement = model.GdMissionStatement ?? "",
                                UserId = user.UserId
                            };
                            _context.Add(gd);
                        }

                        var deputyOffice = await _context.DeputyOffices.FirstOrDefaultAsync(d => d.UserId == user.UserId);
                        if (deputyOffice != null)
                        {
                            _context.DeputyOffices.Remove(deputyOffice);
                        }
                    }
                    else
                    {
                        var deputyOffice = await _context.DeputyOffices.FirstOrDefaultAsync(d => d.UserId == user.UserId);
                        if (deputyOffice != null)
                        {
                            _context.DeputyOffices.Remove(deputyOffice);
                        }

                        var gd = await _context.GeneralDirectorates.FirstOrDefaultAsync(g => g.UserId == user.UserId);
                        if (gd != null)
                        {
                            _context.GeneralDirectorates.Remove(gd);
                        }
                    }

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "تم تحديث بيانات المستخدم بنجاح";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(model.UserId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            model.Roles = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "RoleName", model.RoleId);
            return View(model);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(m => m.UserId == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                // Check if trying to delete own account
                var currentUserIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (currentUserIdClaim != null && int.TryParse(currentUserIdClaim, out int currentUserId) && currentUserId == id)
                {
                    TempData["ErrorMessage"] = "لا يمكنك حذف حسابك الخاص";
                    return RedirectToAction(nameof(Index));
                }

                // Delete related records first to avoid foreign key constraint violations

                // 1. Delete Deputy Office records
                var deputyOffices = await _context.DeputyOffices.Where(d => d.UserId == id).ToListAsync();
                if (deputyOffices.Any())
                {
                    _context.DeputyOffices.RemoveRange(deputyOffices);
                }

                // 2. Delete General Directorate records
                var generalDirectorates = await _context.GeneralDirectorates.Where(g => g.UserId == id).ToListAsync();
                if (generalDirectorates.Any())
                {
                    _context.GeneralDirectorates.RemoveRange(generalDirectorates);
                }

                // 3. Delete any other related records if they exist
                // Add more related entities here if needed
                // Example:
                // var otherRelatedRecords = await _context.OtherTable.Where(o => o.UserId == id).ToListAsync();
                // if (otherRelatedRecords.Any())
                // {
                //     _context.OtherTable.RemoveRange(otherRelatedRecords);
                // }

                // 4. Finally delete the user
                _context.Users.Remove(user);

                // Save all changes
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "تم حذف المستخدم بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the error (you should implement proper logging)
                // _logger.LogError(ex, "Error deleting user with ID {UserId}", id);

                TempData["ErrorMessage"] = "حدث خطأ أثناء حذف المستخدم. الرجاء المحاولة مرة أخرى.";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }

        private void ClearConditionalValidationErrors(IUserFormViewModel model)
        {
            var conditionalFields = new[]
            {
                "DeptoffName", "DeptoffVisionStatement", "DeptoffMissionStatement",
                "GdName", "GdVisionStatement", "GdMissionStatement"
            };

            foreach (var field in conditionalFields)
            {
                ModelState.Remove(field);
            }

            // For edit operations, also clear password validation if not provided
            if (model is UserEditViewModel editModel && string.IsNullOrWhiteSpace(editModel.UserPassword))
            {
                ModelState.Remove("UserPassword");
                ModelState.Remove("ConfirmPassword");
            }
        }
    }
}