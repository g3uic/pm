using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Performance_Management.ApplicationDbContext;
using Performance_Management.Models;
using Performance_Management.ViewModels.AccountVMs;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Performance_Management.Controllers
{
    public class LoginController : Controller
    {
        private readonly PM_DbContext _context;

        public LoginController(PM_DbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserEmail == model.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.UserPassword))
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.UserEmail),
                new Claim(ClaimTypes.GivenName, user.UserFirstName),
                new Claim(ClaimTypes.Surname, user.UserLastName),
                new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProperties);

            return RedirectToAction("RedirectUser", new { role = user.Role?.RoleName });
        }

        public IActionResult RedirectUser(string role)
        {
            switch (role)
            {
                case "Admin":
                    return RedirectToAction("Index", "User");
                case "Department Head":
                    return RedirectToAction("Index", "Department");
                case "Deputy":
                    return RedirectToAction("Index", "DeputyGoal");
                case "General Director":
                    return RedirectToAction("Index", "TopGoal");
                default:
                    return RedirectToAction("Home", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Home", "Home");
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            //var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.DeputyOffices)
                .Include(u => u.GeneralDirectorates)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                return NotFound();
            }

            var model = new ProfileViewModel
            {
                UserId = user.UserId,
                UserFirstName = user.UserFirstName,
                UserLastName = user.UserLastName,
                UserEmail = user.UserEmail,
                UserOfficePhone = user.UserOfficePhone
            };

            if (user.Role?.RoleName == "Deputy" && user.DeputyOffices.Any())
            {
                var deputyOffice = user.DeputyOffices.First();
                model.DeptoffName = deputyOffice.DeptoffName;
                model.DeptoffVisionStatement = deputyOffice.DeptoffVisionStatement;
                model.DeptoffMissionStatement = deputyOffice.DeptoffMissionStatement;
            }
            else if (user.Role?.RoleName == "General Director" && user.GeneralDirectorates.Any())
            {
                var gd = user.GeneralDirectorates.First();
                model.GdName = gd.GdName;
                model.GdVisionStatement = gd.GdVisionStatement;
                model.GdMissionStatement = gd.GdMissionStatement;
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            // Check if email is being changed to one that already exists
            if (user.UserEmail != model.UserEmail &&
                await _context.Users.AnyAsync(u => u.UserEmail == model.UserEmail && u.UserId != userId))
            {
                ModelState.AddModelError("UserEmail", "Email already exists");
                return View(model);
            }

            user.UserFirstName = model.UserFirstName;
            user.UserLastName = model.UserLastName;
            user.UserEmail = model.UserEmail;
            user.UserOfficePhone = model.UserOfficePhone;

            if (!string.IsNullOrEmpty(model.UserPassword))
            {
                user.UserPassword = BCrypt.Net.BCrypt.HashPassword(model.UserPassword);
            }

            _context.Update(user);

            var role = await _context.Roles.FindAsync(user.RoleId);

            if (role?.RoleName == "Deputy")
            {
                var deputyOffice = await _context.DeputyOffices.FirstOrDefaultAsync(d => d.UserId == user.UserId);
                if (deputyOffice != null)
                {
                    deputyOffice.DeptoffName = model.DeptoffName;
                    deputyOffice.DeptoffVisionStatement = model.DeptoffVisionStatement;
                    deputyOffice.DeptoffMissionStatement = model.DeptoffMissionStatement;
                    _context.Update(deputyOffice);
                }
                else
                {
                    deputyOffice = new DeputyOffice
                    {
                        DeptoffName = model.DeptoffName,
                        DeptoffVisionStatement = model.DeptoffVisionStatement,
                        DeptoffMissionStatement = model.DeptoffMissionStatement,
                        UserId = user.UserId
                    };
                    _context.Add(deputyOffice);
                }
            }
            else if (role?.RoleName == "General Director")
            {
                var gd = await _context.GeneralDirectorates.FirstOrDefaultAsync(g => g.UserId == user.UserId);
                if (gd != null)
                {
                    gd.GdName = model.GdName;
                    gd.GdVisionStatement = model.GdVisionStatement;
                    gd.GdMissionStatement = model.GdMissionStatement;
                    _context.Update(gd);
                }
                else
                {
                    gd = new GeneralDirectorate
                    {
                        GdName = model.GdName,
                        GdVisionStatement = model.GdVisionStatement,
                        GdMissionStatement = model.GdMissionStatement,
                        UserId = user.UserId
                    };
                    _context.Add(gd);
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profile updated successfully";
            return RedirectToAction("Profile");
        }
    }
}