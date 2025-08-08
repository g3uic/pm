using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Performance_Management.ApplicationDbContext;
using Performance_Management.Helpers;
using Performance_Management.ViewModels.RoleVMs;
using Performance_Management.ViewModels.UserVMs;
using System.Linq;
using System.Threading.Tasks;

namespace Performance_Management.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly PM_DbContext _context;

        public RoleController(PM_DbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? page)
        {
            var pageNumber = page ?? 1;
            int pageSize = 4; // Adjust as needed

            if (pageNumber < 1)
                pageNumber = 1;

            var query = _context.Roles
                .Include(r => r.Pers)
                .Include(r => r.Users)
                .OrderBy(r => r.RoleName)
                .Select(r => new RoleIndexViewModel
                {
                    RoleId = r.RoleId,
                    RoleName = r.RoleName,
                    UserCount = r.Users.Count,
                    PermissionCount = r.Pers.Count,
                    Permissions = r.Pers.Select(p => new PermissionViewModel
                    {
                        PerId = p.PerId,
                        PerName = p.PerName ?? "No Name",
                        PerDescription = p.PerDescription ?? string.Empty
                    }).ToList()
                });

            var paginatedList = await PaginatedList<RoleIndexViewModel>.CreateAsync(query, pageNumber, pageSize);

            if (paginatedList.TotalPages > 0 && pageNumber > paginatedList.TotalPages)
            {
                return RedirectToAction("Index", new { page = paginatedList.TotalPages });
            }

            return View(paginatedList);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var role = await _context.Roles
                .Include(r => r.Pers)
                .Include(r => r.Users)
                .FirstOrDefaultAsync(m => m.RoleId == id);

            if (role == null)
            {
                return NotFound();
            }

            var model = new RoleDetailsViewModel
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Permissions = role.Pers.Select(p => new PermissionViewModel
                {
                    PerId = p.PerId,
                    PerName = p.PerName ?? "No Name",
                    PerDescription = p.PerDescription ?? string.Empty
                }).ToList(),
                Users = role.Users.Select(u => new UserIndexViewModel
                {
                    UserId = u.UserId,
                    UserFirstName = u.UserFirstName,
                    UserLastName = u.UserLastName,
                    UserEmail = u.UserEmail,
                    RoleName = role.RoleName
                }).ToList()
            };

            return View(model);
        }
    }
}