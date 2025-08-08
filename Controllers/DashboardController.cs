using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Performance_Management.ApplicationDbContext;
using Performance_Management.Models;
using Performance_Management.ViewModels.DashboardVMs;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Performance_Management.Controllers
{
    [Authorize] // Uncommented - ensure user is authenticated
    public class DashboardController : Controller
    {
        private readonly PM_DbContext _context;

        public DashboardController(PM_DbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> HeadDepartment(int? deptId, int? subgoal)
        {
            // Safe way to get user ID with null checking
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction("Index", "Login"); 
            }

            var user = await _context.Users
                .Include(u => u.Departments)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            deptId ??= user?.Departments.FirstOrDefault()?.DeptId ?? 1;

            var subgoals = await _context.SubGoals
                .Where(sg => sg.DeptId == deptId)
                .Include(sg => sg.Kpis)
                .ToListAsync();

            var department = await _context.Departments.FindAsync(deptId);

            var data = subgoals.Select(sg =>
            {
                var kpis = sg.Kpis;
                var average = kpis.Any() ? kpis.Average(kpi =>
                    kpi.KpiTargetValue > 0 ?
                    (decimal)(kpi.KpiActualValue / kpi.KpiTargetValue) * 100 : 0) : 0;

                return new SubGoalPercentage
                {
                    Title = sg.SubgoalTitle,
                    Percentage = (int)Math.Round(average)
                };
            }).ToList();

            var selectedSubGoal = subgoal.HasValue ?
                subgoals.FirstOrDefault(sg => sg.SubgoalId == subgoal) :
                subgoals.FirstOrDefault();

            var kpis = selectedSubGoal?.Kpis ?? Enumerable.Empty<Kpi>();
            var totalTarget = kpis.Sum(k => k.KpiTargetValue);
            var totalActual = kpis.Sum(k => k.KpiActualValue);
            var percentage = totalTarget > 0 ? (int)Math.Round((decimal)(totalActual / totalTarget) * 100) : 0;

            var viewModel = new HeadDepartmentViewModel
            {
                SubGoalPercentages = data,
                SubGoals = subgoals,
                SelectedSubGoal = selectedSubGoal,
                Kpis = kpis.ToList(),
                Percentage = percentage,
                Department = department
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Deputy(bool all = false)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction("Index", "Login"); // Adjust controller/action as needed
            }

            var user = await _context.Users
                .Include(u => u.DeputyOffices)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            var deputyOfficeId = user?.DeputyOffices.FirstOrDefault()?.DeptoffId ?? 1;

            if (deputyOfficeId == 0)
            {
                return View(new DeputyViewModel
                {
                    DeputyGoals = new List<DeputyGoal>(),
                    Summary = new List<GoalSummary>(),
                    DbOffice = null
                });
            }

            var dbOffice = await _context.DeputyOffices.FindAsync(deputyOfficeId);

            var query = _context.DeputyGoals
                .Where(dg => dg.DeptoffId == deputyOfficeId)
                .Include(dg => dg.SubGoals)
                .ThenInclude(sg => sg.Kpis)
                .AsQueryable();

            if (!all)
            {
                query = query.Take(4);
            }

            var deputyGoals = await query.ToListAsync();

            var summary = deputyGoals.Select(dg =>
            {
                var kpis = dg.SubGoals.SelectMany(sg => sg.Kpis).ToList();
                var totalTarget = kpis.Sum(k => k.KpiTargetValue);
                var totalActual = kpis.Sum(k => k.KpiActualValue);
                var achievedCount = kpis.Count(k => k.KpiActualValue >= k.KpiTargetValue);
                var percentage = totalTarget > 0 ? (int)Math.Round((decimal)(totalActual / totalTarget) * 100) : 0;

                return new GoalSummary
                {
                    Title = dg.DeputygoalTitle,
                    Total = kpis.Count,
                    Achieved = achievedCount,
                    Percentage = percentage
                };
            }).ToList();

            var departments = await _context.Departments
                .Where(d => d.DeptoffId == deputyOfficeId)
                .Include(d => d.SubGoals)
                .ThenInclude(sg => sg.Kpis)
                .ToListAsync();

            var departmentStats = departments.Select(d =>
            {
                var kpis = d.SubGoals.SelectMany(sg => sg.Kpis).ToList();
                var totalTarget = kpis.Sum(k => k.KpiTargetValue);
                var totalActual = kpis.Sum(k => k.KpiActualValue);
                var percentage = totalTarget > 0 ? (int)Math.Round((decimal)(totalActual / totalTarget) * 100) : 0;

                return new DepartmentStat
                {
                    Id = d.DeptId,
                    Name = d.DeptName,
                    Percentage = percentage
                };
            }).ToList();

            var viewModel = new DeputyViewModel
            {
                DeputyGoals = deputyGoals,
                Summary = summary,
                DbOffice = dbOffice,
                ShowAll = all,
                DepartmentStats = departmentStats
            };

            return View(viewModel);
        }


        public async Task<IActionResult> GeneralDirector()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var user = await _context.Users
                .Include(u => u.GeneralDirectorate)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            var gd = user?.GeneralDirectorate;

            var topGoals = await _context.TopGoals
                .Include(tg => tg.DeputyGoals)
                    .ThenInclude(dg => dg.SubGoals)
                        .ThenInclude(sg => sg.Kpis)
                .Take(5)
                .ToListAsync();

            var summary = topGoals.Select(topGoal =>
            {
                var deputyPercentages = topGoal.DeputyGoals.Select(dg =>
                {
                    var subGoalPercentages = dg.SubGoals.Select(sg =>
                    {
                        var kpis = sg.Kpis;
                        var subPercentage = kpis.Count > 0
                            ? kpis.Average(kpi =>
                                kpi.KpiTargetValue != 0
                                    ? (decimal)(kpi.KpiActualValue / kpi.KpiTargetValue) * 100
                                    : 0)
                            : 0;
                        return subPercentage;
                    }).ToList();

                    return subGoalPercentages.Count > 0 ? subGoalPercentages.Average() : 0;
                }).ToList();

                var topGoalAvg = deputyPercentages.Count > 0 ? deputyPercentages.Average() : 0;

                var allKpis = topGoal.DeputyGoals
                    .SelectMany(dg => dg.SubGoals)
                    .SelectMany(sg => sg.Kpis)
                    .ToList();

                var achievedCount = allKpis.Count(kpi =>
                    kpi.KpiTargetValue != 0 && kpi.KpiActualValue >= kpi.KpiTargetValue);

                return new GoalSummary
                {
                    Title = topGoal.TopgoalTitle,
                    Total = allKpis.Count,
                    Achieved = achievedCount,
                    Percentage = (int)Math.Round(topGoalAvg)
                };
            }).ToList();

            var sortedSummary = summary.OrderByDescending(s => s.Percentage).ToList();
            var averagePercentage = sortedSummary.Any() ? sortedSummary.Average(s => s.Percentage) : 0;

            var hasUnlinkedGoals = await _context.DeputyGoals.AnyAsync(g => g.TopgoalId == null);

            var deputyOffices = await _context.DeputyOffices
                .Include(d => d.DeputyGoals)
                    .ThenInclude(dg => dg.SubGoals)
                        .ThenInclude(sg => sg.Kpis)
                .ToListAsync();

            var deputyStats = deputyOffices.Select(office =>
            {
                var kpis = office.DeputyGoals
                    .SelectMany(goal => goal.SubGoals)
                    .SelectMany(sg => sg.Kpis)
                    .ToList();

                var kpiPercentages = kpis
                    .Where(k => k.KpiTargetValue != 0)
                    .Select(k => (decimal)(k.KpiActualValue / k.KpiTargetValue) * 100)
                    .ToList();

                var percentage = kpiPercentages.Any() ? (int)Math.Round(kpiPercentages.Average()) : 0;

                return new DepartmentStat
                {
                    Id = office.DeptoffId,
                    Name = office.DeptoffName,
                    Percentage = percentage
                };
            }).OrderByDescending(d => d.Percentage).ToList();

            var viewModel = new ViewModels.GeneralDirectorViewModel
            {
                Summary = sortedSummary,
                AveragePercentage = (int)Math.Round(averagePercentage),
                HasUnlinkedGoals = hasUnlinkedGoals,
                DeputyStats = deputyStats,
                Gd = gd
            };

            return View(viewModel);
        }
    }
}
}