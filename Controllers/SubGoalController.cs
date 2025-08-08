using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Performance_Management.ApplicationDbContext;
using Performance_Management.Helpers;
using Performance_Management.Models;
using Performance_Management.ViewModels.SubGoalVMs;
using System;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace Performance_Management.Controllers
{
    [Authorize]
    public class SubGoalController : Controller
    {
        private readonly PM_DbContext _context;

        public SubGoalController(PM_DbContext context)
        {
            _context = context;
        }

        // GET: SubGoal
        public async Task<IActionResult> Index(int? page)
        {
            var pageNumber = page ?? 1;
            int pageSize = 10;

            // Ensure page number is at least 1
            if (pageNumber < 1)
                pageNumber = 1;

            var query = _context.SubGoals
                .Include(s => s.Dept)
                .Include(s => s.Deputygoal)
                .OrderBy(s => s.SubgoalNumber)
                .Select(s => new SubGoalIndexViewModel
                {
                    SubgoalId = s.SubgoalId,
                    SubgoalTitle = s.SubgoalTitle,
                    SubgoalNumber = s.SubgoalNumber ?? 0,
                    SubgoalDueDate = s.SubgoalDueDate.HasValue ?
                        s.SubgoalDueDate.Value.ToDateTime(TimeOnly.MinValue) :
                        DateTime.MinValue,
                    DepartmentName = s.Dept.DeptName,
                    DeputyGoalTitle = s.Deputygoal.DeputygoalTitle
                });

            var paginatedList = await PaginatedList<SubGoalIndexViewModel>.CreateAsync(query, pageNumber, pageSize);

            // If the requested page is beyond available pages, redirect to last page
            if (paginatedList.TotalPages > 0 && pageNumber > paginatedList.TotalPages)
            {
                return RedirectToAction("Index", new { page = paginatedList.TotalPages });
            }

            return View(paginatedList);
        }

        // GET: SubGoal/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new SubGoalCreateEditViewModel();

            // Initialize with today's date
            viewModel.SubgoalDueDate = DateTime.Today;

            // Get departments and deputy goals
            var departments = await _context.Departments.ToListAsync();
            var deputyGoals = await _context.DeputyGoals.ToListAsync();

            // Create SelectLists
            ViewBag.Departments = new SelectList(departments, "DeptId", "DeptName");
            ViewBag.DeputyGoals = new SelectList(deputyGoals, "DeputygoalId", "DeputygoalTitle");

            return View(viewModel);
        }

        // POST: SubGoal/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubGoalCreateEditViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                if (viewModel.SubgoalDueDate < DateTime.Today)
                {
                    ModelState.AddModelError("SubgoalDueDate", "تاريخ الاستحقاق يجب أن يكون اليوم أو بعده");
                }

                if (await _context.SubGoals.AnyAsync(s => s.SubgoalNumber == viewModel.SubgoalNumber))
                {
                    ModelState.AddModelError("SubgoalNumber", "رقم الهدف الفرعي موجود مسبقاً");
                }

                if (ModelState.IsValid)
                {
                    var subGoal = new SubGoal
                    {
                        SubgoalTitle = viewModel.SubgoalTitle,
                        SubgoalNumber = viewModel.SubgoalNumber,
                        SubgoalDueDate = DateOnly.FromDateTime(viewModel.SubgoalDueDate),
                        DeputygoalId = viewModel.DeputygoalId > 0 ? viewModel.DeputygoalId : (int?)null,
                        DeptId = viewModel.DeptId > 0 ? viewModel.DeptId : (int?)null
                    };

                    _context.Add(subGoal);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "تمت إضافة الهدف الفرعي بنجاح";
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "DeptId", "DeptName", viewModel.DeptId);
            ViewBag.DeputyGoals = new SelectList(await _context.DeputyGoals.ToListAsync(), "DeputygoalId", "DeputygoalTitle", viewModel.DeputygoalId);
            return View(viewModel);
        }

        // GET: SubGoal/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subGoal = await _context.SubGoals.FindAsync(id);
            if (subGoal == null)
            {
                return NotFound();
            }

            var viewModel = new SubGoalCreateEditViewModel
            {
                SubgoalId = subGoal.SubgoalId,
                SubgoalTitle = subGoal.SubgoalTitle,
                SubgoalNumber = subGoal.SubgoalNumber ?? 0,
                SubgoalDueDate = subGoal.SubgoalDueDate.HasValue ?
                    subGoal.SubgoalDueDate.Value.ToDateTime(TimeOnly.MinValue) :
                    DateTime.MinValue,
                DeputygoalId = subGoal.DeputygoalId ?? 0,
                DeptId = subGoal.DeptId ?? 0
            };

            ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "DeptId", "DeptName", viewModel.DeptId);
            ViewBag.DeputyGoals = new SelectList(await _context.DeputyGoals.ToListAsync(), "DeputygoalId", "DeputygoalTitle", viewModel.DeputygoalId);
            return View(viewModel);
        }

        // POST: SubGoal/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SubGoalCreateEditViewModel viewModel)
        {
            if (id != viewModel.SubgoalId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (viewModel.SubgoalDueDate < DateTime.Today)
                {
                    ModelState.AddModelError("SubgoalDueDate", "تاريخ الاستحقاق يجب أن يكون اليوم أو بعده");
                }

                // Get the current record to compare the original number
                var currentSubGoal = await _context.SubGoals.FindAsync(viewModel.SubgoalId);
                if (currentSubGoal == null)
                {
                    return NotFound();
                }

                // Only check for duplicate number if the user actually changed it
                if (currentSubGoal.SubgoalNumber != viewModel.SubgoalNumber)
                {
                    if (await _context.SubGoals.AnyAsync(s => s.SubgoalNumber == viewModel.SubgoalNumber))
                    {
                        ModelState.AddModelError("SubgoalNumber", "رقم الهدف الفرعي موجود مسبقاً");
                    }
                }

                if (ModelState.IsValid)
                {
                    // Update the existing entity instead of creating a new one
                    currentSubGoal.SubgoalTitle = viewModel.SubgoalTitle;
                    currentSubGoal.SubgoalNumber = viewModel.SubgoalNumber;
                    currentSubGoal.SubgoalDueDate = DateOnly.FromDateTime(viewModel.SubgoalDueDate);
                    currentSubGoal.DeputygoalId = viewModel.DeputygoalId > 0 ? viewModel.DeputygoalId : (int?)null;
                    currentSubGoal.DeptId = viewModel.DeptId > 0 ? viewModel.DeptId : (int?)null;

                    try
                    {
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "تم تحديث الهدف الفرعي بنجاح";
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!SubGoalExists(currentSubGoal.SubgoalId))
                        {
                            return NotFound();
                        }
                        throw;
                    }
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "DeptId", "DeptName", viewModel.DeptId);
            ViewBag.DeputyGoals = new SelectList(await _context.DeputyGoals.ToListAsync(), "DeputygoalId", "DeputygoalTitle", viewModel.DeputygoalId);
            return View(viewModel);
        }

        // POST: SubGoal/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subGoal = await _context.SubGoals.FindAsync(id);
            if (subGoal == null)
            {
                return NotFound();
            }

            _context.SubGoals.Remove(subGoal);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "تم حذف الهدف الفرعي بنجاح";
            return RedirectToAction(nameof(Index));
        }

        private bool SubGoalExists(int id)
        {
            return _context.SubGoals.Any(e => e.SubgoalId == id);
        }
    }
}