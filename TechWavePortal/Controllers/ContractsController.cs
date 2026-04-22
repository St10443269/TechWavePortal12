using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechWavePortal.Data;
using TechWavePortal.Models;

namespace TechWavePortal.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ContractsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Contracts
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Contracts.Include(c => c.Client);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Contracts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.ContractId == id);

            if (contract == null)
            {
                return NotFound();
            }

            return View(contract);
        }

        // GET: Contracts/Create
        public IActionResult Create()
        {
            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "Name");
            return View();
        }

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ContractId,ClientId,StartDate,EndDate,Status,ServiceLevel,SignedAgreementFileName")] Contract contract,
            IFormFile? signedAgreementFile)
        {
            if (signedAgreementFile != null && signedAgreementFile.Length > 0)
            {
                var extension = Path.GetExtension(signedAgreementFile.FileName).ToLower();

                if (extension != ".pdf")
                {
                    ModelState.AddModelError("SignedAgreementFileName", "Only PDF files are allowed for signed agreements.");
                }
            }

            if (ModelState.IsValid)
            {
                if (signedAgreementFile != null && signedAgreementFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "agreements");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(signedAgreementFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await signedAgreementFile.CopyToAsync(fileStream);
                    }

                    contract.SignedAgreementFileName = uniqueFileName;
                }

                _context.Add(contract);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "Name", contract.ClientId);
            return View(contract);
        }

        // GET: Contracts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
            {
                return NotFound();
            }

            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "Name", contract.ClientId);
            return View(contract);
        }

        // POST: Contracts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ContractId,ClientId,StartDate,EndDate,Status,ServiceLevel,SignedAgreementFileName")] Contract contract,
            IFormFile? signedAgreementFile)
        {
            if (id != contract.ContractId)
            {
                return NotFound();
            }

            var existingContract = await _context.Contracts.AsNoTracking()
                .FirstOrDefaultAsync(c => c.ContractId == id);

            if (existingContract == null)
            {
                return NotFound();
            }

            if (signedAgreementFile != null && signedAgreementFile.Length > 0)
            {
                var extension = Path.GetExtension(signedAgreementFile.FileName).ToLower();

                if (extension != ".pdf")
                {
                    ModelState.AddModelError("SignedAgreementFileName", "Only PDF files are allowed for signed agreements.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    contract.SignedAgreementFileName = existingContract.SignedAgreementFileName;

                    if (signedAgreementFile != null && signedAgreementFile.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "agreements");

                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }

                        if (!string.IsNullOrEmpty(existingContract.SignedAgreementFileName))
                        {
                            var oldFilePath = Path.Combine(uploadsFolder, existingContract.SignedAgreementFileName);

                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(signedAgreementFile.FileName);
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await signedAgreementFile.CopyToAsync(fileStream);
                        }

                        contract.SignedAgreementFileName = uniqueFileName;
                    }

                    _context.Update(contract);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContractExists(contract.ContractId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "Name", contract.ClientId);
            return View(contract);
        }

        // GET: Contracts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.ContractId == id);

            if (contract == null)
            {
                return NotFound();
            }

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
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Contracts/DownloadAgreement/5
        public async Task<IActionResult> DownloadAgreement(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null || string.IsNullOrEmpty(contract.SignedAgreementFileName))
            {
                return NotFound();
            }

            var filePath = Path.Combine(
                _webHostEnvironment.WebRootPath,
                "uploads",
                "agreements",
                contract.SignedAgreementFileName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

            return File(fileBytes, "application/pdf", contract.SignedAgreementFileName);
        }

        private bool ContractExists(int id)
        {
            return _context.Contracts.Any(e => e.ContractId == id);
        }
    }
}