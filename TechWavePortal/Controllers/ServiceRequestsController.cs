using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechWavePortal.Data;
using TechWavePortal.Models;
using TechWavePortal.Services;

namespace TechWavePortal.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ExchangeRateService _exchangeRateService;

        public ServiceRequestsController(ApplicationDbContext context, ExchangeRateService exchangeRateService)
        {
            _context = context;
            _exchangeRateService = exchangeRateService;
        }

        // GET: ServiceRequests
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ServiceRequestStatus? status)
        {
            var serviceRequests = _context.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c.Client)
                .AsQueryable();

            if (startDate.HasValue)
            {
                serviceRequests = serviceRequests.Where(s => s.CreatedDate.Date >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                serviceRequests = serviceRequests.Where(s => s.CreatedDate.Date <= endDate.Value.Date);
            }

            if (status.HasValue)
            {
                serviceRequests = serviceRequests.Where(s => s.Status == status.Value);
            }

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.Status = status?.ToString();

            return View(await serviceRequests.ToListAsync());
        }

        // GET: ServiceRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequest = await _context.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(m => m.ServiceRequestId == id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            return View(serviceRequest);
        }

        // GET: ServiceRequests/Create
        public IActionResult Create()
        {
            var activeContracts = _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status != ContractStatus.Expired && c.Status != ContractStatus.OnHold)
                .ToList();

            ViewData["ContractId"] = new SelectList(
                activeContracts,
                "ContractId",
                "ContractDisplayName");

            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ServiceRequestId,ContractId,Description,CostUsd,CostZar,Status,CreatedDate")] ServiceRequest serviceRequest)
        {
            var contract = await _context.Contracts
                .FirstOrDefaultAsync(c => c.ContractId == serviceRequest.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("ContractId", "Please select a valid contract.");
            }
            else if (contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)
            {
                ModelState.AddModelError("ContractId", "You cannot create a service request for an expired or on-hold contract.");
            }

            if (ModelState.IsValid)
            {
                serviceRequest.CreatedDate = DateTime.Now;
                serviceRequest.CostZar = await _exchangeRateService.ConvertUsdToZarAsync(serviceRequest.CostUsd);

                _context.Add(serviceRequest);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            var activeContracts = await _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status != ContractStatus.Expired && c.Status != ContractStatus.OnHold)
                .ToListAsync();

            ViewData["ContractId"] = new SelectList(
                activeContracts,
                "ContractId",
                "ContractDisplayName",
                serviceRequest.ContractId);

            return View(serviceRequest);
        }

        // GET: ServiceRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequest = await _context.ServiceRequests.FindAsync(id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            var activeContracts = await _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status != ContractStatus.Expired && c.Status != ContractStatus.OnHold)
                .ToListAsync();

            ViewData["ContractId"] = new SelectList(
                activeContracts,
                "ContractId",
                "ContractDisplayName",
                serviceRequest.ContractId);

            return View(serviceRequest);
        }

        // POST: ServiceRequests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ServiceRequestId,ContractId,Description,CostUsd,CostZar,Status,CreatedDate")] ServiceRequest serviceRequest)
        {
            if (id != serviceRequest.ServiceRequestId)
            {
                return NotFound();
            }

            var contract = await _context.Contracts
                .FirstOrDefaultAsync(c => c.ContractId == serviceRequest.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("ContractId", "Please select a valid contract.");
            }
            else if (contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)
            {
                ModelState.AddModelError("ContractId", "You cannot assign a service request to an expired or on-hold contract.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    serviceRequest.CostZar = await _exchangeRateService.ConvertUsdToZarAsync(serviceRequest.CostUsd);

                    _context.Update(serviceRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiceRequestExists(serviceRequest.ServiceRequestId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            var activeContracts = await _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status != ContractStatus.Expired && c.Status != ContractStatus.OnHold)
                .ToListAsync();

            ViewData["ContractId"] = new SelectList(
                activeContracts,
                "ContractId",
                "ContractDisplayName",
                serviceRequest.ContractId);

            return View(serviceRequest);
        }

        // GET: ServiceRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequest = await _context.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(m => m.ServiceRequestId == id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            return View(serviceRequest);
        }

        // POST: ServiceRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(id);

            if (serviceRequest != null)
            {
                _context.ServiceRequests.Remove(serviceRequest);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool ServiceRequestExists(int id)
        {
            return _context.ServiceRequests.Any(e => e.ServiceRequestId == id);
        }
    }
}