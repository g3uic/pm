using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Performance_Management.ApplicationDbContext;
using Performance_Management.Helpers;
using Performance_Management.Models;
using Performance_Management.ViewModels.TopGoalVMs;
using System;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace Performance_Management.Controllers
{
    public class TopGoalController : Controller
    {
        private readonly PM_DbContext _context;

        public TopGoalController(PM_DbContext context)
        {
            _context = context;
        }

        // GET: TopGoal
        public async Task<IActionResult> Index(int? page)
        {
            var pageNumber = page ?? 1;
            int pageSize = 10;

            var query = _context.TopGoals
                .Include(t => t.Gd)
                .OrderBy(t => t.TopgoalNumber)
                .Select(t => new TopGoalIndexViewModel
                {
                    TopgoalId = t.TopgoalId,
                    TopgoalTitle = t.TopgoalTitle,
                    TopgoalNumber = t.TopgoalNumber ?? 0,
                    TopgoalDueDate = t.TopgoalDueDate.HasValue ?
                        t.TopgoalDueDate.Value.ToDateTime(TimeOnly.MinValue) :
                        DateTime.MinValue,
                    GeneralDirectorateName = t.Gd.GdName
                });

            var paginatedList = await PaginatedList<TopGoalIndexViewModel>.CreateAsync(query, pageNumber, pageSize);

            return View(paginatedList);
        }

        // GET: TopGoal/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.GeneralDirectorates = await _context.GeneralDirectorates.ToListAsync();
            return View(new TopGoalCreateEditViewModel
            {
                TopgoalDueDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TopGoalCreateEditViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (viewModel.TopgoalDueDate < DateTime.Today)
                    {
                        ModelState.AddModelError("TopgoalDueDate", "يجب أن يكون تاريخ الاستحقاق اليوم أو بعده");
                    }

                    if (await _context.TopGoals.AnyAsync(t => t.TopgoalNumber == viewModel.TopgoalNumber))
                    {
                        ModelState.AddModelError("TopgoalNumber", "رقم الهدف هذا موجود بالفعل");
                    }

                    if (ModelState.IsValid)
                    {
                        var topGoal = new TopGoal
                        {
                            TopgoalTitle = viewModel.TopgoalTitle,
                            TopgoalNumber = viewModel.TopgoalNumber,
                            TopgoalDueDate = DateOnly.FromDateTime(viewModel.TopgoalDueDate),
                            GdId = viewModel.GdId > 0 ? viewModel.GdId : (int?)null
                        };

                        _context.Add(topGoal);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "تم إضافة الهدف بنجاح";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "حدث خطأ أثناء محاولة إضافة الهدف";
                // Log the exception here
            }

            ViewBag.GeneralDirectorates = await _context.GeneralDirectorates.ToListAsync();
            return View(viewModel);
        }

        // GET: TopGoal/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "الهدف غير موجود";
                return RedirectToAction(nameof(Index));
            }

            var topGoal = await _context.TopGoals.FindAsync(id);
            if (topGoal == null)
            {
                TempData["ErrorMessage"] = "الهدف غير موجود";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new TopGoalCreateEditViewModel
            {
                TopgoalId = topGoal.TopgoalId,
                TopgoalTitle = topGoal.TopgoalTitle,
                TopgoalNumber = topGoal.TopgoalNumber ?? 0,
                TopgoalDueDate = topGoal.TopgoalDueDate.HasValue ?
                    topGoal.TopgoalDueDate.Value.ToDateTime(TimeOnly.MinValue) :
                    DateTime.Today,
                GdId = topGoal.GdId ?? 0
            };

            ViewBag.GeneralDirectorates = await _context.GeneralDirectorates.ToListAsync();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TopGoalCreateEditViewModel viewModel)
        {
            if (id != viewModel.TopgoalId)
            {
                TempData["ErrorMessage"] = "الهدف غير موجود";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (ModelState.IsValid)
                {
                    if (viewModel.TopgoalDueDate < DateTime.Today)
                    {
                        ModelState.AddModelError("TopgoalDueDate", "يجب أن يكون تاريخ الاستحقاق اليوم أو بعده");
                    }

                    if (await _context.TopGoals.AnyAsync(t => t.TopgoalNumber == viewModel.TopgoalNumber && t.TopgoalId != viewModel.TopgoalId))
                    {
                        ModelState.AddModelError("TopgoalNumber", "رقم الهدف هذا موجود بالفعل");
                    }

                    if (ModelState.IsValid)
                    {
                        var topGoal = new TopGoal
                        {
                            TopgoalId = viewModel.TopgoalId ?? 0,
                            TopgoalTitle = viewModel.TopgoalTitle,
                            TopgoalNumber = viewModel.TopgoalNumber,
                            TopgoalDueDate = DateOnly.FromDateTime(viewModel.TopgoalDueDate),
                            GdId = viewModel.GdId > 0 ? viewModel.GdId : (int?)null
                        };

                        _context.Update(topGoal);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "تم تحديث الهدف بنجاح";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TopGoalExists(viewModel.TopgoalId ?? 0))
                {
                    TempData["ErrorMessage"] = "الهدف غير موجود";
                    return RedirectToAction(nameof(Index));
                }
                TempData["ErrorMessage"] = "حدث خطأ أثناء محاولة تحديث الهدف";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "حدث خطأ أثناء محاولة تحديث الهدف";
            }

            ViewBag.GeneralDirectorates = await _context.GeneralDirectorates.ToListAsync();
            return View(viewModel);
        }

        // FIXED DELETE ACTION - Changed route parameter to accept id from URL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var topGoal = await _context.TopGoals
                    .Include(t => t.DeputyGoals) // إذا كان هناك علاقات
                    .FirstOrDefaultAsync(t => t.TopgoalId == id);

                if (topGoal == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "الهدف غير موجود"
                    });
                }

                // التحقق من وجود بيانات مرتبطة
                if (topGoal.DeputyGoals?.Any() == true)
                {
                    return Json(new
                    {
                        success = false,
                        message = "لا يمكن حذف الهدف لأنه مرتبط بأهداف أخرى"
                    });
                }

                _context.TopGoals.Remove(topGoal);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "تم حذف الهدف بنجاح"
                });
            }
            catch (DbUpdateException ex)
            {
                // تسجيل الخطأ
                return Json(new
                {
                    success = false,
                    message = "خطأ في قاعدة البيانات: " + ex.InnerException?.Message
                });
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ
                return Json(new
                {
                    success = false,
                    message = "حدث خطأ غير متوقع: " + ex.Message
                });
            }
        }

        private bool TopGoalExists(int id)
        {
            return _context.TopGoals.Any(e => e.TopgoalId == id);
        }
    }
}