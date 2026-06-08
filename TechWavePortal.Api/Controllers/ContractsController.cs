using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechWavePortal.Api.Data;
using TechWavePortal.Api.Dtos;
using TechWavePortal.Api.Models;
using Microsoft.AspNetCore.Authorization;
namespace TechWavePortal.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ContractsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ContractsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/contracts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContractDto>>> GetContracts(
            [FromQuery] ContractStatus? status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var query = _context.Contracts
                .Include(c => c.Client)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(c => c.Status == status.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(c => c.StartDate.Date >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(c => c.EndDate.Date <= endDate.Value.Date);
            }

            var contracts = await query
                .Select(c => new ContractDto
                {
                    ContractId = c.ContractId,
                    ClientId = c.ClientId,
                    ClientName = c.Client != null ? c.Client.Name : "",
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    Status = c.Status.ToString(),
                    ServiceLevel = c.ServiceLevel,
                    SignedAgreementFileName = c.SignedAgreementFileName
                })
                .ToListAsync();

            return Ok(contracts);
        }

        // GET: api/contracts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ContractDto>> GetContract(int id)
        {
            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.ContractId == id);

            if (contract == null)
            {
                return NotFound();
            }

            var contractDto = new ContractDto
            {
                ContractId = contract.ContractId,
                ClientId = contract.ClientId,
                ClientName = contract.Client != null ? contract.Client.Name : "",
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status.ToString(),
                ServiceLevel = contract.ServiceLevel,
                SignedAgreementFileName = contract.SignedAgreementFileName
            };

            return Ok(contractDto);
        }

        // POST: api/contracts
        [HttpPost]
        public async Task<ActionResult<ContractDto>> PostContract(CreateContractDto createContractDto)
        {
            var clientExists = await _context.Clients.AnyAsync(c => c.ClientId == createContractDto.ClientId);

            if (!clientExists)
            {
                return BadRequest("The selected client does not exist.");
            }

            var contract = new Contract
            {
                ClientId = createContractDto.ClientId,
                StartDate = createContractDto.StartDate,
                EndDate = createContractDto.EndDate,
                Status = createContractDto.Status,
                ServiceLevel = createContractDto.ServiceLevel,
                SignedAgreementFileName = createContractDto.SignedAgreementFileName
            };

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            var savedContract = await _context.Contracts
                .Include(c => c.Client)
                .FirstAsync(c => c.ContractId == contract.ContractId);

            var contractDto = new ContractDto
            {
                ContractId = savedContract.ContractId,
                ClientId = savedContract.ClientId,
                ClientName = savedContract.Client != null ? savedContract.Client.Name : "",
                StartDate = savedContract.StartDate,
                EndDate = savedContract.EndDate,
                Status = savedContract.Status.ToString(),
                ServiceLevel = savedContract.ServiceLevel,
                SignedAgreementFileName = savedContract.SignedAgreementFileName
            };

            return CreatedAtAction(nameof(GetContract), new { id = contract.ContractId }, contractDto);
        }

        // PUT: api/contracts/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutContract(int id, UpdateContractDto dto)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
            {
                return NotFound();
            }

            var clientExists = await _context.Clients.AnyAsync(c => c.ClientId == dto.ClientId);

            if (!clientExists)
            {
                return BadRequest("The selected client does not exist.");
            }

            contract.ClientId = dto.ClientId;
            contract.StartDate = dto.StartDate;
            contract.EndDate = dto.EndDate;
            contract.Status = dto.Status;
            contract.ServiceLevel = dto.ServiceLevel;
            contract.SignedAgreementFileName = dto.SignedAgreementFileName;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PATCH: api/contracts/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateContractStatus(int id, UpdateContractStatusDto updateStatusDto)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
            {
                return NotFound();
            }

            contract.Status = updateStatusDto.Status;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/contracts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContract(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
            {
                return NotFound();
            }

            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}