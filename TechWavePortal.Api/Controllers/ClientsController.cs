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
    public class ClientsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/clients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
        {
            var clients = await _context.Clients
                .Select(c => new ClientDto
                {
                    ClientId = c.ClientId,
                    Name = c.Name,
                    ContactDetails = c.ContactDetails,
                    Region = c.Region
                })
                .ToListAsync();

            return Ok(clients);
        }

        // GET: api/clients/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDto>> GetClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            return Ok(new ClientDto
            {
                ClientId = client.ClientId,
                Name = client.Name,
                ContactDetails = client.ContactDetails,
                Region = client.Region
            });
        }

        // POST: api/clients
        [HttpPost]
        public async Task<ActionResult<ClientDto>> PostClient(CreateClientDto createClientDto)
        {
            var client = new Client
            {
                Name = createClientDto.Name,
                ContactDetails = createClientDto.ContactDetails,
                Region = createClientDto.Region
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            var clientDto = new ClientDto
            {
                ClientId = client.ClientId,
                Name = client.Name,
                ContactDetails = client.ContactDetails,
                Region = client.Region
            };

            return CreatedAtAction(nameof(GetClient), new { id = client.ClientId }, clientDto);
        }

        // PUT: api/clients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutClient(int id, UpdateClientDto updateClientDto)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            client.Name = updateClientDto.Name;
            client.ContactDetails = updateClientDto.ContactDetails;
            client.Region = updateClientDto.Region;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/clients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}