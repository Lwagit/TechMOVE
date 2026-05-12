using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechMoveSystem.Data;
using TechMoveSystem.Models;

namespace TechMoveSystem.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContractsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Contracts
        public async Task<IActionResult> Index(
            string status,
            DateTime? startDate,
            DateTime? endDate)
        {
            var contracts = _context.Contracts
                .Include(c => c.Client)
                .AsQueryable();

            // FILTER BY STATUS
            if (!string.IsNullOrEmpty(status))
            {
                contracts = contracts.Where(c => c.Status == status);
            }

            // FILTER BY START DATE
            if (startDate.HasValue)
            {
                contracts = contracts.Where(c => c.StartDate >= startDate.Value);
            }

            // FILTER BY END DATE
            if (endDate.HasValue)
            {
                contracts = contracts.Where(c => c.EndDate <= endDate.Value);
            }

            return View(await contracts.ToListAsync());
        }

        // GET: Contracts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null)
                return NotFound();

            return View(contract);
        }

        // GET: Contracts/Create
        public IActionResult Create()
        {
            ViewData["ClientId"] =
                new SelectList(_context.Clients, "Id", "Name");

            return View();
        }

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Contract contract,
            IFormFile agreementFile)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ClientId"] =
                    new SelectList(_context.Clients, "Id", "Name", contract.ClientId);

                return View(contract);
            }

            // PDF VALIDATION
            if (agreementFile != null)
            {
                var extension = Path.GetExtension(agreementFile.FileName);

                if (extension.ToLower() != ".pdf")
                {
                    ModelState.AddModelError("", "Only PDF files are allowed.");

                    ViewData["ClientId"] =
                        new SelectList(_context.Clients, "Id", "Name", contract.ClientId);

                    return View(contract);
                }

                // CREATE UPLOAD FOLDER
                string uploadsFolder =
                    Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                Directory.CreateDirectory(uploadsFolder);

                // UNIQUE FILE NAME
                string fileName = Guid.NewGuid().ToString() + extension;

                string filePath = Path.Combine(uploadsFolder, fileName);

                // SAVE FILE
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await agreementFile.CopyToAsync(stream);
                }

                contract.AgreementFilePath = fileName;
            }

            _context.Add(contract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // DOWNLOAD PDF (FIXED)
        // =========================
        public IActionResult DownloadFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return NotFound();

            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/uploads",
                fileName);

            if (!System.IO.File.Exists(path))
                return NotFound();

            var bytes = System.IO.File.ReadAllBytes(path);

            return File(bytes, "application/pdf", fileName);
        }

        // GET: Contracts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
                return NotFound();

            ViewData["ClientId"] =
                new SelectList(_context.Clients, "Id", "Name", contract.ClientId);

            return View(contract);
        }

        // POST: Contracts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contract contract)
        {
            if (id != contract.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contract);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContractExists(contract.Id))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["ClientId"] =
                new SelectList(_context.Clients, "Id", "Name", contract.ClientId);

            return View(contract);
        }

        // GET: Contracts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null)
                return NotFound();

            return View(contract);
        }

        // POST: Contracts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract != null)
            {
                _context.Contracts.Remove(contract);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // SEARCH (LINQ FILTERING)
        public async Task<IActionResult> Search(
            DateTime? startDate,
            DateTime? endDate,
            string status)
        {
            var contracts = _context.Contracts
                .Include(c => c.Client)
                .AsQueryable();

            if (startDate.HasValue)
                contracts = contracts.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                contracts = contracts.Where(c => c.EndDate <= endDate.Value);

            if (!string.IsNullOrEmpty(status))
                contracts = contracts.Where(c => c.Status == status);

            return View("Index", await contracts.ToListAsync());
        }

        private bool ContractExists(int id)
        {
            return _context.Contracts.Any(e => e.Id == id);
        }
    }
}