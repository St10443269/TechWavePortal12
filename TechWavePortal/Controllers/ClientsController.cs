using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TechWavePortal.Dtos;
using TechWavePortal.Models;

namespace TechWavePortal.Controllers
{
    public class ClientsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ClientsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient CreateAuthorizedClient()
        {
            var httpClient = _httpClientFactory.CreateClient("TechWaveApi");

            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return httpClient;
        }

        // GET: Clients
        public async Task<IActionResult> Index()
        {
            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync("api/Clients");

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<Client>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var clientDtos = JsonSerializer.Deserialize<List<ClientDto>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<ClientDto>();

            var clients = clientDtos.Select(c => new Client
            {
                ClientId = c.ClientId,
                Name = c.Name,
                ContactDetails = c.ContactDetails,
                Region = c.Region
            }).ToList();

            return View(clients);
        }

        // GET: Clients/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync($"api/Clients/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var clientDto = JsonSerializer.Deserialize<ClientDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (clientDto == null)
            {
                return NotFound();
            }

            var model = new Client
            {
                ClientId = clientDto.ClientId,
                Name = clientDto.Name,
                ContactDetails = clientDto.ContactDetails,
                Region = clientDto.Region
            };

            return View(model);
        }

        // GET: Clients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,ContactDetails,Region")] Client clientModel)
        {
            if (!ModelState.IsValid)
            {
                return View(clientModel);
            }

            var createDto = new CreateClientDto
            {
                Name = clientModel.Name,
                ContactDetails = clientModel.ContactDetails,
                Region = clientModel.Region
            };

            var httpClient = CreateAuthorizedClient();
            var json = JsonSerializer.Serialize(createDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("api/Clients", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty,
                    string.IsNullOrWhiteSpace(errorText)
                        ? "Unable to create client through the API."
                        : $"API error: {response.StatusCode} - {errorText}");
                return View(clientModel);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Clients/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync($"api/Clients/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var clientDto = JsonSerializer.Deserialize<ClientDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (clientDto == null)
            {
                return NotFound();
            }

            var model = new Client
            {
                ClientId = clientDto.ClientId,
                Name = clientDto.Name,
                ContactDetails = clientDto.ContactDetails,
                Region = clientDto.Region
            };

            return View(model);
        }

        // POST: Clients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClientId,Name,ContactDetails,Region")] Client client)
        {
            if (id != client.ClientId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(client);
            }

            var updateDto = new UpdateClientDto
            {
                Name = client.Name,
                ContactDetails = client.ContactDetails,
                Region = client.Region
            };

            var httpClient = CreateAuthorizedClient();
            var json = JsonSerializer.Serialize(updateDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PutAsync($"api/Clients/{id}", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty,
                    string.IsNullOrWhiteSpace(errorText)
                        ? "Unable to update client through the API."
                        : $"API error: {response.StatusCode} - {errorText}");
                return View(client);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Clients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync($"api/Clients/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var clientDto = JsonSerializer.Deserialize<ClientDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (clientDto == null)
            {
                return NotFound();
            }

            var model = new Client
            {
                ClientId = clientDto.ClientId,
                Name = clientDto.Name,
                ContactDetails = clientDto.ContactDetails,
                Region = clientDto.Region
            };

            return View(model);
        }

        // POST: Clients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.DeleteAsync($"api/Clients/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                TempData["Message"] = string.IsNullOrWhiteSpace(errorText)
                    ? "Unable to delete client through the API."
                    : $"API error: {response.StatusCode} - {errorText}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}