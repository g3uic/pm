// Controllers/DeputyGoalController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Performance_Management.ApplicationDbContext;
using Performance_Management.Helpers;
using Performance_Management.Models;
using Performance_Management.ViewModels.DeputyGoalVMs;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Performance_Management.Controllers
{
    public class DeputyGoalController : Controller
    {
        private readonly PM_DbContext _context;

        public DeputyGoalController(PM_DbContext context)
        {
            _context = context;
        }

        // GET: DeputyGoal
        public async Task<IActionResult> Index(int? page)
        {
            const int pageSize = 10;
            int pageNumber = page ?? 1;

            var deputyGoalsQuery = _context.DeputyGoals
                .Include(d => d.Topgoal)
                .Include(d => d.Deptoff)
                .OrderBy(d => d.DeputygoalNumber);

            var paginatedDeputyGoals = await PaginatedList<DeputyGoal>.CreateAsync(
                deputyGoalsQuery, pageNumber, pageSize);

            var viewModel = new DeputyGoalIndexViewModel
            {
                DeputyGoals = paginatedDeputyGoals,
                IsAdmin = User.IsInRole("Admin")
            };

            return View(viewModel);
        }

        // GET: DeputyGoal/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new DeputyGoalViewModel
            {
                TopGoals = await _context.TopGoals.ToListAsync(),
                DeputyGoalDueDate = DateOnly.FromDateTime(DateTime.Today)
            };

            if (User.IsInRole("Admin"))
            {
                viewModel.DeputyOffices = await _context.DeputyOffices.ToListAsync();
            }
            else if (User.IsInRole("Deputy"))
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                var userOffice = await _context.DeputyOffices
                    .FirstOrDefaultAsync(d => d.UserId == userId);

                if (userOffice == null)
                {
                    TempData["ErrorMessage"] = "لم يتم العثور على مكتب النائب الخاص بك";
                    return RedirectToAction(nameof(Index));
                }

                viewModel.DeptoffId = userOffice.DeptoffId;
                // Store the office info for display purposes
                viewModel.DeputyOffices = new List<DeputyOffice> { userOffice };
            }

            return View(viewModel);
        }

        // POST: DeputyGoal/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeputyGoalViewModel viewModel)
        {
            ModelState.Remove("TopGoals");
            ModelState.Remove("DeputyOffices");

            // If user is Deputy, ensure they can only create for their office
            if (User.IsInRole("Deputy"))
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                var userOffice = await _context.DeputyOffices
                    .FirstOrDefaultAsync(d => d.UserId == userId);

                if (userOffice == null)
                {
                    TempData["ErrorMessage"] = "لم يتم العثور على مكتب النائب الخاص بك";
                    return RedirectToAction(nameof(Index));
                }

                // Force the DeptoffId to be the user's office
                viewModel.DeptoffId = userOffice.DeptoffId;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Debug logging - you can remove this later
                    System.Diagnostics.Debug.WriteLine($"Checking DeptoffId: {viewModel.DeptoffId}");

                    // Verify the DeptoffId exists
                    var officeExists = await _context.DeputyOffices
                        .AnyAsync(d => d.DeptoffId == viewModel.DeptoffId);

                    System.Diagnostics.Debug.WriteLine($"Office exists: {officeExists}");

                    if (!officeExists)
                    {
                        // Log all available offices for debugging
                        var allOffices = await _context.DeputyOffices.ToListAsync();
                        System.Diagnostics.Debug.WriteLine($"Available offices: {string.Join(", ", allOffices.Select(o => $"ID:{o.DeptoffId} Name:{o.DeptoffName}"))}");

                        ModelState.AddModelError("DeptoffId", "مكتب النائب المحدد غير موجود");

                        // Reload dropdown data
                        viewModel.TopGoals = await _context.TopGoals.ToListAsync();
                        if (User.IsInRole("Admin"))
                        {
                            viewModel.DeputyOffices = await _context.DeputyOffices.ToListAsync();
                        }
                        else if (User.IsInRole("Deputy"))
                        {
                            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                            var userOffice = await _context.DeputyOffices
                                .FirstOrDefaultAsync(d => d.UserId == userId);
                            viewModel.DeputyOffices = userOffice != null ? new List<DeputyOffice> { userOffice } : new List<DeputyOffice>();
                        }

                        return View(viewModel);
                    }

                    var deputyGoal = new DeputyGoal
                    {
                        DeputygoalTitle = viewModel.DeputyGoalTitle,
                        DeputygoalNumber = viewModel.DeputyGoalNumber,
                        DeputygoalDueDate = viewModel.DeputyGoalDueDate,
                        TopgoalId = viewModel.TopGoalId,
                        DeptoffId = viewModel.DeptoffId
                    };

                    _context.Add(deputyGoal);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "تمت إضافة هدف النائب بنجاح.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 547))
                    {
                        ModelState.AddModelError("", "خطأ في البيانات المرجعية. أحد الحقول المرتبطة بقيمة غير موجودة.");
                    }
                    else
                    {
                        ModelState.AddModelError("", $"خطأ في قاعدة البيانات: {ex.InnerException?.Message ?? ex.Message}");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"حدث خطأ غير متوقع: {ex.Message}");
                }
            }

            // Reload dropdown data for failed validation
            viewModel.TopGoals = await _context.TopGoals.ToListAsync();
            if (User.IsInRole("Admin"))
            {
                viewModel.DeputyOffices = await _context.DeputyOffices.ToListAsync();
            }
            else if (User.IsInRole("Deputy"))
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                var userOffice = await _context.DeputyOffices
                    .FirstOrDefaultAsync(d => d.UserId == userId);
                viewModel.DeputyOffices = userOffice != null ? new List<DeputyOffice> { userOffice } : new List<DeputyOffice>();
            }

            return View(viewModel);
        }

        // GET: DeputyGoal/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var deputyGoal = await _context.DeputyGoals.FindAsync(id);
            if (deputyGoal == null)
            {
                return NotFound();
            }

            var viewModel = new DeputyGoalViewModel
            {
                DeputyGoalId = deputyGoal.DeputygoalId,
                DeputyGoalTitle = deputyGoal.DeputygoalTitle,
                DeputyGoalNumber = deputyGoal.DeputygoalNumber ?? 0,
                DeputyGoalDueDate = deputyGoal.DeputygoalDueDate ?? DateOnly.FromDateTime(DateTime.Today),
                TopGoalId = deputyGoal.TopgoalId ?? 0,
                DeptoffId = deputyGoal.DeptoffId ?? 0,
                TopGoals = await _context.TopGoals.ToListAsync()
            };

            if (User.IsInRole("Admin"))
            {
                viewModel.DeputyOffices = await _context.DeputyOffices.ToListAsync();
            }
            else if (User.IsInRole("Deputy"))
            {
                // Ensure Deputy can only edit their own office's goals
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                var userOffice = await _context.DeputyOffices
                    .FirstOrDefaultAsync(d => d.UserId == userId);

                if (userOffice == null || userOffice.DeptoffId != deputyGoal.DeptoffId)
                {
                    TempData["ErrorMessage"] = "ليس لديك صلاحية لتعديل هذا الهدف";
                    return RedirectToAction(nameof(Index));
                }

                viewModel.DeputyOffices = new List<DeputyOffice> { userOffice };
            }

            return View(viewModel);
        }

        // POST: DeputyGoal/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DeputyGoalViewModel viewModel)
        {
            if (id != viewModel.DeputyGoalId)
            {
                return NotFound();
            }

            ModelState.Remove("TopGoals");
            ModelState.Remove("DeputyOffices");

            // If user is Deputy, ensure they can only edit for their office
            if (User.IsInRole("Deputy"))
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                var userOffice = await _context.DeputyOffices
                    .FirstOrDefaultAsync(d => d.UserId == userId);

                if (userOffice == null)
                {
                    TempData["ErrorMessage"] = "لم يتم العثور على مكتب النائب الخاص بك";
                    return RedirectToAction(nameof(Index));
                }

                // Force the DeptoffId to be the user's office
                viewModel.DeptoffId = userOffice.DeptoffId;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Verify the DeptoffId exists
                    var officeExists = await _context.DeputyOffices
                        .AnyAsync(d => d.DeptoffId == viewModel.DeptoffId);

                    if (!officeExists)
                    {
                        ModelState.AddModelError("DeptoffId", "مكتب النائب المحدد غير موجود");

                        // Reload dropdown data
                        viewModel.TopGoals = await _context.TopGoals.ToListAsync();
                        if (User.IsInRole("Admin"))
                        {
                            viewModel.DeputyOffices = await _context.DeputyOffices.ToListAsync();
                        }
                        else if (User.IsInRole("Deputy"))
                        {
                            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                            var userOffice = await _context.DeputyOffices
                                .FirstOrDefaultAsync(d => d.UserId == userId);
                            viewModel.DeputyOffices = userOffice != null ? new List<DeputyOffice> { userOffice } : new List<DeputyOffice>();
                        }

                        return View(viewModel);
                    }

                    var deputyGoal = new DeputyGoal
                    {
                        DeputygoalId = viewModel.DeputyGoalId,
                        DeputygoalTitle = viewModel.DeputyGoalTitle,
                        DeputygoalNumber = viewModel.DeputyGoalNumber,
                        DeputygoalDueDate = viewModel.DeputyGoalDueDate,
                        TopgoalId = viewModel.TopGoalId,
                        DeptoffId = viewModel.DeptoffId
                    };

                    _context.Update(deputyGoal);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "تم تعديل هدف النائب بنجاح.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DeputyGoalExists(viewModel.DeputyGoalId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 547))
                    {
                        ModelState.AddModelError("", "خطأ في البيانات المرجعية. أحد الحقول المرتبطة بقيمة غير موجودة.");
                    }
                    else
                    {
                        ModelState.AddModelError("", $"خطأ في قاعدة البيانات: {ex.InnerException?.Message ?? ex.Message}");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"حدث خطأ غير متوقع: {ex.Message}");
                }
            }

            // Reload dropdown data for failed validation
            viewModel.TopGoals = await _context.TopGoals.ToListAsync();
            if (User.IsInRole("Admin"))
            {
                viewModel.DeputyOffices = await _context.DeputyOffices.ToListAsync();
            }
            else if (User.IsInRole("Deputy"))
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                var userOffice = await _context.DeputyOffices
                    .FirstOrDefaultAsync(d => d.UserId == userId);
                viewModel.DeputyOffices = userOffice != null ? new List<DeputyOffice> { userOffice } : new List<DeputyOffice>();
            }

            return View(viewModel);
        }

        // POST: DeputyGoal/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var deputyGoal = await _context.DeputyGoals.FindAsync(id);
                if (deputyGoal == null)
                {
                    // Return JSON response for AJAX
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = false, message = "الهدف غير موجود" });
                    }
                    return NotFound();
                }

                // Check if user has permission to delete (for Deputy role)
                if (User.IsInRole("Deputy"))
                {
                    var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                    var userOffice = await _context.DeputyOffices
                        .FirstOrDefaultAsync(d => d.UserId == userId);

                    if (userOffice == null || userOffice.DeptoffId != deputyGoal.DeptoffId)
                    {
                        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        {
                            return Json(new { success = false, message = "ليس لديك صلاحية لحذف هذا الهدف" });
                        }
                        TempData["ErrorMessage"] = "ليس لديك صلاحية لحذف هذا الهدف";
                        return RedirectToAction(nameof(Index));
                    }
                }

                _context.DeputyGoals.Remove(deputyGoal);
                await _context.SaveChangesAsync();

                // Return JSON response for AJAX
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "تم حذف هدف النائب بنجاح" });
                }

                TempData["SuccessMessage"] = "تم حذف هدف النائب بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete error: {ex.Message}");

                // Return JSON response for AJAX
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = "حدث خطأ أثناء محاولة الحذف: " + ex.Message });
                }

                TempData["ErrorMessage"] = "حدث خطأ أثناء محاولة الحذف";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool DeputyGoalExists(int id)
        {
            return _context.DeputyGoals.Any(e => e.DeputygoalId == id);
        }
    }
}