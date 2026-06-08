using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechWavePortal.Api.Data;
using TechWavePortal.Api.Dtos;
using TechWavePortal.Api.Models;
using TechWavePortal.Api.Services;
using Microsoft.AspNetCore.Authorization;

namespace TechWavePortal.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ExchangeRateService _exchangeRateService;

        public ServiceRequestsController(ApplicationDbContext context, ExchangeRateService exchangeRateService)
        {
            _context = context;
            _exchangeRateService = exchangeRateService;
        }

        // GET: api/servicerequests
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceRequestDto>>> GetServiceRequests(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] ServiceRequestStatus? status)
        {
            var query = _context.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c.Client)
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(s => s.CreatedDate.Date >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(s => s.CreatedDate.Date <= endDate.Value.Date);
            }

            if (status.HasValue)
            {
                query = query.Where(s => s.Status == status.Value);
            }

            var results = await query
                .Select(s => new ServiceRequestDto
                {
                    ServiceRequestId = s.ServiceRequestId,
                    ContractId = s.ContractId,
                    ContractName = s.Contract != null
                        ? (s.Contract.Client != null ? s.Contract.Client.Name + " - " + s.Contract.ServiceLevel : s.Contract.ServiceLevel)
                        : "",
                    Description = s.Description,
                    CostUsd = s.CostUsd,
                    CostZar = s.CostZar,
                    Status = s.Status.ToString(),
                    CreatedDate = s.CreatedDate
                })
                .ToListAsync();

            return Ok(results);
        }

        // GET: api/servicerequests/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceRequestDto>> GetServiceRequest(int id)
        {
            var s = await _context.ServiceRequests
                .Include(x => x.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(x => x.ServiceRequestId == id);

            if (s == null)
            {
                return NotFound();
            }

            return Ok(new ServiceRequestDto
            {
                ServiceRequestId = s.ServiceRequestId,
                ContractId = s.ContractId,
                ContractName = s.Contract != null
                    ? (s.Contract.Client != null ? s.Contract.Client.Name + " - " + s.Contract.ServiceLevel : s.Contract.ServiceLevel)
                    : "",
                Description = s.Description,
                CostUsd = s.CostUsd,
                CostZar = s.CostZar,
                Status = s.Status.ToString(),
                CreatedDate = s.CreatedDate
            });
        }

        // POST: api/servicerequests
        [HttpPost]
        public async Task<ActionResult<ServiceRequestDto>> PostServiceRequest(CreateServiceRequestDto dto)
        {
            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.ContractId == dto.ContractId);

            if (contract == null)
            {
                return BadRequest("The selected contract does not exist.");
            }

            if (contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)
            {
                return BadRequest("You cannot create a service request for an expired or on-hold contract.");
            }

            var costZar = await _exchangeRateService.ConvertUsdToZarAsync(dto.CostUsd);

            var serviceRequest = new ServiceRequest
            {
                ContractId = dto.ContractId,
                Description = dto.Description,
                CostUsd = dto.CostUsd,
                CostZar = costZar,
                Status = dto.Status,
                CreatedDate = DateTime.Now
            };

            _context.ServiceRequests.Add(serviceRequest);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetServiceRequest), new { id = serviceRequest.ServiceRequestId }, new ServiceRequestDto
            {
                ServiceRequestId = serviceRequest.ServiceRequestId,
                ContractId = serviceRequest.ContractId,
                ContractName = contract.Client != null ? contract.Client.Name + " - " + contract.ServiceLevel : contract.ServiceLevel,
                Description = serviceRequest.Description,
                CostUsd = serviceRequest.CostUsd,
                CostZar = serviceRequest.CostZar,
                Status = serviceRequest.Status.ToString(),
                CreatedDate = serviceRequest.CreatedDate
            });
        }

        // PUT: api/servicerequests/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutServiceRequest(int id, UpdateServiceRequestDto dto)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            var contract = await _context.Contracts.FindAsync(dto.ContractId);

            if (contract == null)
            {
                return BadRequest("The selected contract does not exist.");
            }

            if (contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)
            {
                return BadRequest("You cannot assign a service request to an expired or on-hold contract.");
            }

            serviceRequest.ContractId = dto.ContractId;
            serviceRequest.Description = dto.Description;
            serviceRequest.CostUsd = dto.CostUsd;
            serviceRequest.CostZar = await _exchangeRateService.ConvertUsdToZarAsync(dto.CostUsd);
            serviceRequest.Status = dto.Status;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PATCH: api/servicerequests/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateServiceRequestStatus(int id, UpdateServiceRequestStatusDto dto)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            serviceRequest.Status = dto.Status;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/servicerequests/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteServiceRequest(int id)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            _context.ServiceRequests.Remove(serviceRequest);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}