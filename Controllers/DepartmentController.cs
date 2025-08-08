using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Performance_Management.ApplicationDbContext;
using Performance_Management.Helpers;
using Performance_Management.Models;
using Performance_Management.ViewModels.DepartmentVMs;
using System.Linq;
using System.Threading.Tasks;

namespace Performance_Management.Controllers
{
    [Authorize(Roles = "Admin,Department Head")]
    public class DepartmentController : Controller
    {
        private readonly PM_DbContext _context;

        public DepartmentController(PM_DbContext context)
        {
            _context = context;
        }

        // GET: Department with pagination
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var departmentsQuery = _context.Departments
                .Include(d => d.User)
                .Include(d => d.Deptoff)
                .OrderBy(d => d.DeptName);

            var paginatedDepartments = await PaginatedList<Department>.CreateAsync(
                departmentsQuery, page, pageSize);

            var viewModel = new DepartmentIndexViewModel
            {
                Departments = paginatedDepartments
            };

            return View(viewModel);
        }

        // GET: Department/Create
        public async Task<IActionResult> Create()
        {
            // Get all Department Head users (no restriction on assignment)
            var departmentHeads = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.RoleId == 3)
                .ToListAsync();

            var offices = await _context.DeputyOffices.ToListAsync();

            var viewModel = new DepartmentCreateViewModel
            {
                USER_ID = null,
                DEPTOFF_ID = null,
                AvailableUsers = departmentHeads,
                Offices = offices
            };

            return View(viewModel);
        }

        // POST: Department/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepartmentCreateViewModel viewModel)
        {
            // Manual validation for dropdowns
            if (!viewModel.USER_ID.HasValue || viewModel.USER_ID.Value <= 0)
            {
                ModelState.AddModelError("USER_ID", "يجب اختيار رئيس قسم صالح");
            }

            if (!viewModel.DEPTOFF_ID.HasValue || viewModel.DEPTOFF_ID.Value <= 0)
            {
                ModelState.AddModelError("DEPTOFF_ID", "يجب اختيار مكتب نائب صالح");
            }

            // Check for duplicate department name
            if (!string.IsNullOrEmpty(viewModel.DEPT_NAME))
            {
                var existingDeptName = await _context.Departments
                    .AnyAsync(d => d.DeptName.ToLower() == viewModel.DEPT_NAME.ToLower());

                if (existingDeptName)
                {
                    ModelState.AddModelError("DEPT_NAME", "اسم القسم موجود بالفعل");
                }
            }

            // NEW: Check for exact duplicate (same name + same head + same office)
            if (viewModel.USER_ID.HasValue && viewModel.DEPTOFF_ID.HasValue && !string.IsNullOrEmpty(viewModel.DEPT_NAME))
            {
                var exactDuplicate = await _context.Departments
                    .AnyAsync(d => d.DeptName.ToLower() == viewModel.DEPT_NAME.ToLower()
                              && d.UserId == viewModel.USER_ID.Value
                              && d.DeptoffId == viewModel.DEPTOFF_ID.Value);

                if (exactDuplicate)
                {
                    ModelState.AddModelError("", "هذا القسم موجود بالفعل بنفس رئيس القسم ومكتب النائب");
                }
            }

            if (ModelState.IsValid)
            {
                var department = new Department
                {
                    DeptName = viewModel.DEPT_NAME,
                    UserId = viewModel.USER_ID.Value,
                    DeptoffId = viewModel.DEPTOFF_ID.Value
                };

                _context.Add(department);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "تمت إضافة الإدارة بنجاح";
                return RedirectToAction(nameof(Index));
            }

            // Reload data if validation fails
            viewModel.AvailableUsers = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.RoleId == 3)
                .ToListAsync();
            viewModel.Offices = await _context.DeputyOffices.ToListAsync();

            return View(viewModel);
        }

        // GET: Department/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }

            // Get all Department Head users (no restriction on assignment)
            var departmentHeads = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.RoleId == 3)
                .ToListAsync();

            var offices = await _context.DeputyOffices.ToListAsync();

            var viewModel = new DepartmentEditViewModel
            {
                DEPT_ID = department.DeptId,
                DEPT_NAME = department.DeptName,
                USER_ID = department.UserId ?? 1,
                DEPTOFF_ID = department.DeptoffId ?? 1,
                AvailableUsers = departmentHeads,
                Offices = offices
            };

            return View(viewModel);
        }

        // POST: Department/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DepartmentEditViewModel viewModel)
        {
            if (id != viewModel.DEPT_ID)
            {
                return NotFound();
            }

            // Check for duplicate department name (excluding current department)
            if (!string.IsNullOrEmpty(viewModel.DEPT_NAME))
            {
                var existingDeptName = await _context.Departments
                    .AnyAsync(d => d.DeptName.ToLower() == viewModel.DEPT_NAME.ToLower() && d.DeptId != id);

                if (existingDeptName)
                {
                    ModelState.AddModelError("DEPT_NAME", "اسم القسم موجود بالفعل");
                }
            }

            // NEW: Check for exact duplicate (same name + same head + same office, excluding current department)
            var exactDuplicate = await _context.Departments
                .AnyAsync(d => d.DeptName.ToLower() == viewModel.DEPT_NAME.ToLower()
                          && d.UserId == viewModel.USER_ID
                          && d.DeptoffId == viewModel.DEPTOFF_ID
                          && d.DeptId != id);

            if (exactDuplicate)
            {
                ModelState.AddModelError("", "هذا القسم موجود بالفعل بنفس رئيس القسم ومكتب النائب");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var department = await _context.Departments.FindAsync(id);
                    if (department == null)
                    {
                        return NotFound();
                    }

                    department.DeptName = viewModel.DEPT_NAME;
                    department.UserId = viewModel.USER_ID;
                    department.DeptoffId = viewModel.DEPTOFF_ID;

                    _context.Update(department);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "تم تحديث بيانات الإدارة بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepartmentExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Reload data if validation fails
            viewModel.AvailableUsers = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.RoleId == 3)
                .ToListAsync();
            viewModel.Offices = await _context.DeputyOffices.ToListAsync();

            return View(viewModel);
        }

        // GET: Department/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .Include(d => d.User)
                .Include(d => d.Deptoff)
                .FirstOrDefaultAsync(m => m.DeptId == id);

            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        // POST: Department/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department != null)
            {
                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "تم حذف الإدارة";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DepartmentExists(int id)
        {
            return _context.Departments.Any(e => e.DeptId == id);
        }
    }
}