using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Performance_Management.Models;
using Performance_Management.ApplicationDbContext;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Performance_Management.ViewModels.EvidenceVMs;
using Performance_Management.Helpers;

namespace Performance_Management.Controllers
{
    public class EvidenceController : Controller
    {
        private readonly PM_DbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public EvidenceController(PM_DbContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        // GET: Evidence
        public async Task<IActionResult> Index(int? KPI_ID, int? SUBGOAL_ID, int? USER_ID,
           bool? EVIDENCE_IS_FAILURE_RELATED, string? date_from, string? date_to, int? pageNumber)
        {
            int pageSize = 12;
            var query = _context.Evidences
                .Include(e => e.Kpi)
                .Include(e => e.User)
                .Include(e => e.Kpi.Subgoal)  // Changed from SubGoal to Subgoal
                .AsQueryable();

            if (KPI_ID.HasValue)
            {
                query = query.Where(e => e.KpiId == KPI_ID);
            }

            if (SUBGOAL_ID.HasValue)
            {
                query = query.Where(e => e.Kpi.SubgoalId == SUBGOAL_ID);  // Changed from SubGoal to Subgoal
            }

            if (USER_ID.HasValue)
            {
                query = query.Where(e => e.UserId == USER_ID);
            }

            if (EVIDENCE_IS_FAILURE_RELATED.HasValue)
            {
                query = query.Where(e => e.EvidenceIsFailureRelated == EVIDENCE_IS_FAILURE_RELATED);
            }

            if (!string.IsNullOrEmpty(date_from))
            {
                if (DateTime.TryParse(date_from, out var fromDate))
                {
                    query = query.Where(e => e.EvidenceUploadDate >= fromDate);
                }
            }

            if (!string.IsNullOrEmpty(date_to))
            {
                if (DateTime.TryParse(date_to, out var toDate))
                {
                    query = query.Where(e => e.EvidenceUploadDate <= toDate);
                }
            }

            query = query.OrderByDescending(e => e.EvidenceUploadDate);

            var evidences = await PaginatedList<Evidence>.CreateAsync(query.AsNoTracking(), pageNumber ?? 1, pageSize);
            var kpis = await _context.Kpis.OrderBy(k => k.KpiTitle).Select(k => new { k.KpiId, k.KpiTitle }).ToListAsync();
            var subgoals = await _context.SubGoals.OrderBy(s => s.SubgoalTitle).Select(s => new { s.SubgoalId, s.SubgoalTitle }).ToListAsync();

            var viewModel = new EvidenceIndexViewModel
            {
                Evidences = evidences,
                Kpis = kpis.Select(k => new Kpi { KpiId = k.KpiId, KpiTitle = k.KpiTitle }),
                SubGoals = subgoals.Select(s => new SubGoal { SubgoalId = s.SubgoalId, SubgoalTitle = s.SubgoalTitle }),
                KPI_ID = KPI_ID,
                SUBGOAL_ID = SUBGOAL_ID,
                USER_ID = USER_ID,
                EVIDENCE_IS_FAILURE_RELATED = EVIDENCE_IS_FAILURE_RELATED,
                date_from = date_from,
                date_to = date_to
            };

            return View(viewModel);
        }


        // POST: Evidence/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EvidenceViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                if (viewModel.EvidenceAttachment == null || viewModel.EvidenceAttachment.Length == 0)
                {
                    ModelState.AddModelError("EvidenceAttachment", "Please select a file");
                    return View(viewModel);
                }

                var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".jpg", ".png" };
                var fileExtension = Path.GetExtension(viewModel.EvidenceAttachment.FileName).ToLower();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("EvidenceAttachment", "Only PDF, DOC, DOCX, JPG, and PNG files are allowed");
                    return View(viewModel);
                }

                var uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await viewModel.EvidenceAttachment.CopyToAsync(fileStream);
                }

                var evidence = new Evidence
                {
                    EvidenceComment = viewModel.EvidenceComment,
                    EvidenceAttachment = uniqueFileName,
                    EvidenceUploadDate = DateTime.Now,
                    EvidenceIsFailureRelated = viewModel.EvidenceIsFailureRelated,
                    EvidenceFailureType = viewModel.EvidenceIsFailureRelated ? viewModel.EvidenceFailureType : null,
                    KpiId = viewModel.KpiId,
                    UserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)
                };

                _context.Add(evidence);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        // GET: Evidence/Render/5
        public async Task<IActionResult> Render(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kpi = await _context.Kpis
                .Include(k => k.Evidences)
                .FirstOrDefaultAsync(m => m.KpiId == id);

            if (kpi == null)
            {
                return NotFound();
            }

            return View(kpi);
        }

        // POST: Evidence/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evidence = await _context.Evidences.FindAsync(id);
            if (evidence == null)
            {
                return NotFound();
            }

            // Delete the file
            if (!string.IsNullOrEmpty(evidence.EvidenceAttachment))
            {
                var filePath = Path.Combine(_hostingEnvironment.WebRootPath, "uploads", evidence.EvidenceAttachment);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _context.Evidences.Remove(evidence);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}