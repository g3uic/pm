using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Performance_Management.ApplicationDbContext;
using Performance_Management.Helpers;
using Performance_Management.Models;
using Performance_Management.ViewModels.KpiVMs;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Performance_Management.Controllers
{
    public class KPIController : Controller
    {
        private readonly PM_DbContext _context;

        public KPIController(PM_DbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string subgoalId, int? page)
        {
            int pageSize = 5;
            int pageNumber = page ?? 1;

            var viewModel = new KpiIndexViewModel();
            try
            {
                // Always load SubGoals for the dropdown
                viewModel.SubGoals = await _context.SubGoals.ToListAsync();

                // Handle different cases
                if (string.IsNullOrEmpty(subgoalId) || subgoalId == "all")
                {
                    var subGoalsQuery = _context.SubGoals
                        .Include(s => s.Kpis)
                        .Include(s => s.Deputygoal)
                        .ThenInclude(d => d.Topgoal)
                        .AsQueryable();

                    viewModel.AllSubGoals = await PaginatedList<SubGoal>.CreateAsync(subGoalsQuery, pageNumber, pageSize);
                }
                else if (int.TryParse(subgoalId, out int id))
                {
                    viewModel.SubGoal = await _context.SubGoals
                        .Include(s => s.Kpis)
                        .Include(s => s.Deputygoal)
                        .ThenInclude(d => d.Topgoal)
                        .FirstOrDefaultAsync(s => s.SubgoalId == id);

                    if (viewModel.SubGoal == null)
                    {
                        return NotFound();
                    }
                    viewModel.Kpis = viewModel.SubGoal.Kpis?.ToList() ?? new List<Kpi>();
                }
                else
                {
                    return NotFound();
                }

                // Initialize Kpis list if it's null
                if (viewModel.Kpis == null)
                {
                    viewModel.Kpis = new List<Kpi>();
                }
            }
            catch (Exception ex)
            {
                // Log the exception (you can use ILogger here)
                // For debugging, you might want to see the actual error
                throw; // Remove this in production and handle gracefully
            }

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Store(int subgoalId, KpiViewModel model)
        {
            if (ModelState.IsValid)
            {
                var subGoal = await _context.SubGoals.FindAsync(subgoalId);
                if (subGoal == null)
                {
                    return NotFound();
                }

                var kpi = new Kpi
                {
                    SubgoalId = subGoal.SubgoalId,
                    KpiTitle = model.KpiTitle,
                    KpiTargetValue = model.KpiTargetValue,
                    KpiActualValue = model.KpiActualValue ?? 0,
                    KpiDueDate = model.KpiDueDate.HasValue ? DateOnly.FromDateTime(model.KpiDueDate.Value) : null,
                    KpiProject = model.KpiProject,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Add(kpi);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تمت إضافة مؤشر الأداء بنجاح.";
                return RedirectToAction(nameof(Index), new { subgoalId = subgoalId });
            }

            // If we got this far, something failed, redisplay form
            return RedirectToAction(nameof(Index), new { subgoalId = subgoalId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, KpiViewModel model)
        {
            if (id != model.KpiId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var kpi = await _context.Kpis.FindAsync(id);
                    if (kpi == null)
                    {
                        return NotFound();
                    }

                    kpi.KpiTitle = model.KpiTitle;
                    kpi.KpiTargetValue = model.KpiTargetValue;
                    kpi.KpiActualValue = model.KpiActualValue ?? 0;
                    kpi.KpiDueDate = model.KpiDueDate.HasValue ? DateOnly.FromDateTime(model.KpiDueDate.Value) : null;
                    kpi.KpiProject = model.KpiProject;
                    kpi.UpdatedAt = DateTime.Now;

                    _context.Update(kpi);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تم تحديث مؤشر الأداء بنجاح";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KpiExists(model.KpiId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index), new { subgoalId = model.SubgoalId });
            }
            return RedirectToAction(nameof(Index), new { subgoalId = model.SubgoalId });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var kpi = await _context.Kpis.FindAsync(id);
                if (kpi == null)
                {
                    TempData["Error"] = "مؤشر الأداء غير موجود";
                    return NotFound();
                }

                var subGoalId = kpi.SubgoalId;
                var kpiTitle = kpi.KpiTitle; // Store title for success message

                _context.Kpis.Remove(kpi);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"تم حذف مؤشر الأداء '{kpiTitle}' بنجاح";
                return RedirectToAction(nameof(Index), new { subgoalId = subGoalId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "حدث خطأ أثناء حذف مؤشر الأداء";
                // Log the exception if you have logging
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Increment(int id)
        {
            var kpi = await _context.Kpis.FindAsync(id);
            if (kpi == null)
            {
                return NotFound();
            }

            if (kpi.KpiActualValue >= kpi.KpiTargetValue)
            {
                TempData["Error"] = "لا يمكن أن تتجاوز نسبة الإنجاز 100٪";
                return RedirectToAction(nameof(Index), new { subgoalId = kpi.SubgoalId });
            }

            kpi.KpiActualValue++;
            kpi.UpdatedAt = DateTime.Now;
            _context.Update(kpi);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تمت زيادة نسبة الإنجاز بنجاح";
            return RedirectToAction(nameof(Index), new { subgoalId = kpi.SubgoalId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Decrement(int id)
        {
            var kpi = await _context.Kpis.FindAsync(id);
            if (kpi == null)
            {
                return NotFound();
            }

            if (kpi.KpiActualValue <= 0)
            {
                TempData["Error"] = "لا يمكن أن تكون نسبة الإنجاز أقل من 0";
                return RedirectToAction(nameof(Index), new { subgoalId = kpi.SubgoalId });
            }

            kpi.KpiActualValue--;
            kpi.UpdatedAt = DateTime.Now;
            _context.Update(kpi);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم تقليل نسبة الإنجاز بنجاح";
            return RedirectToAction(nameof(Index), new { subgoalId = kpi.SubgoalId });
        }

        [HttpGet]
        public async Task<IActionResult> GetEvidences(int id)
        {
            var kpi = await _context.Kpis
                .Include(k => k.Subgoal)
                .FirstOrDefaultAsync(k => k.KpiId == id);

            if (kpi == null)
            {
                return NotFound();
            }

            var evidences = await _context.Evidences
                .Where(e => e.KpiId == id)
                .ToListAsync();

            ViewBag.KpiTitle = kpi.KpiTitle;
            ViewBag.SubGoalTitle = kpi.Subgoal?.SubgoalTitle ?? "—";

            return PartialView("_EvidenceListView", evidences);
        }

        private bool KpiExists(int id)
        {
            return _context.Kpis.Any(e => e.KpiId == id);
        }
    }
}