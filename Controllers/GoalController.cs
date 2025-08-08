using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Performance_Management.ApplicationDbContext;
using Performance_Management.Helpers;
using Performance_Management.Models;
using Performance_Management.ViewModels.GoalVMs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Performance_Management.ViewModels.GoalVMs.GoalTreeViewModel;

namespace Performance_Management.Controllers
{
    public class GoalController : Controller
    {
        private readonly PM_DbContext _context;
        private const int DefaultPageSize = 10;

        public GoalController(PM_DbContext context)
        {
            _context = context;
        }

        // GET: Goal/Tree
        public async Task<IActionResult> Tree(int pageIndex = 1, int pageSize = DefaultPageSize)
        {
            var topGoalsQuery = _context.TopGoals
                .Include(t => t.Gd)
                .Include(t => t.DeputyGoals)
                    .ThenInclude(d => d.Deptoff)
                .Include(t => t.DeputyGoals)
                    .ThenInclude(d => d.SubGoals)
                        .ThenInclude(s => s.Dept)
                .OrderBy(t => t.TopgoalNumber)  // Add ordering for consistent pagination
                .AsQueryable();

            var paginatedTopGoals = await PaginatedList<TopGoal>.CreateAsync(
                topGoalsQuery, pageIndex, pageSize);

            var viewModel = new GoalTreeViewModel
            {
                TopGoals = paginatedTopGoals.Select(t => new GoalTreeViewModel.TopGoalNode
                {
                    TopgoalId = t.TopgoalId,
                    TopgoalTitle = t.TopgoalTitle ?? string.Empty,
                    TopgoalNumber = t.TopgoalNumber ?? 0,
                    GeneralDirectorateName = t.Gd?.GdName ?? string.Empty,
                    DeputyGoals = t.DeputyGoals?.Select(d => new GoalTreeViewModel.DeputyGoalNode
                    {
                        DeputygoalId = d.DeputygoalId,
                        DeputygoalTitle = d.DeputygoalTitle ?? string.Empty,
                        DeputyOfficeName = d.Deptoff?.DeptoffName ?? string.Empty,
                        SubGoals = d.SubGoals?.Select(s => new GoalTreeViewModel.SubGoalNode
                        {
                            SubgoalId = s.SubgoalId,
                            SubgoalTitle = s.SubgoalTitle ?? string.Empty,
                            DepartmentName = s.Dept?.DeptName ?? string.Empty
                        }).ToList() ?? new List<GoalTreeViewModel.SubGoalNode>()
                    }).ToList() ?? new List<GoalTreeViewModel.DeputyGoalNode>()
                }).ToList(),
                Pagination = new PaginationInfo
                {
                    CurrentPage = paginatedTopGoals.PageIndex,
                    TotalPages = paginatedTopGoals.TotalPages,
                    PageSize = paginatedTopGoals.PageSize,
                    TotalItems = paginatedTopGoals.TotalItems,
                    HasPreviousPage = paginatedTopGoals.HasPreviousPage,
                    HasNextPage = paginatedTopGoals.HasNextPage
                }
            };

            return View(viewModel);
        }
    }
}