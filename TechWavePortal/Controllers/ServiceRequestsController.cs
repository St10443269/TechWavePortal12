using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TechWavePortal.Dtos;
using TechWavePortal.Models;

namespace TechWavePortal.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ServiceRequestsController(IHttpClientFactory httpClientFactory)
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

        // GET: ServiceRequests
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ServiceRequestStatus? status)
        {
            var httpClient = CreateAuthorizedClient();

            var queryParams = new List<string>();

            if (startDate.HasValue)
                queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");

            if (endDate.HasValue)
                queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");

            if (status.HasValue)
                queryParams.Add($"status={(int)status.Value}");

            var url = "api/ServiceRequests";
            if (queryParams.Any())
                url += "?" + string.Join("&", queryParams);

            var response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
                ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
                ViewBag.Status = status?.ToString();
                TempData["Message"] = $"API error loading service requests: {response.StatusCode}";
                return View(new List<ServiceRequest>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var dtos = JsonSerializer.Deserialize<List<ServiceRequestDto>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<ServiceRequestDto>();

            var models = dtos.Select(s => new ServiceRequest
            {
                ServiceRequestId = s.ServiceRequestId,
                ContractId = s.ContractId,
                Description = s.Description,
                CostUsd = s.CostUsd,
                CostZar = s.CostZar,
                Status = Enum.TryParse<ServiceRequestStatus>(s.Status, out var parsedStatus) ? parsedStatus : ServiceRequestStatus.Pending,
                CreatedDate = s.CreatedDate,
                Contract = new Contract
                {
                    ServiceLevel = s.ContractName
                }
            }).ToList();

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.Status = status?.ToString();

            return View(models);
        }

        // GET: ServiceRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync($"api/ServiceRequests/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = $"API error loading service request details: {response.StatusCode}";
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var dto = JsonSerializer.Deserialize<ServiceRequestDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (dto == null)
            {
                return NotFound();
            }

            var model = new ServiceRequest
            {
                ServiceRequestId = dto.ServiceRequestId,
                ContractId = dto.ContractId,
                Description = dto.Description,
                CostUsd = dto.CostUsd,
                CostZar = dto.CostZar,
                Status = Enum.TryParse<ServiceRequestStatus>(dto.Status, out var parsedStatus) ? parsedStatus : ServiceRequestStatus.Pending,
                CreatedDate = dto.CreatedDate,
                Contract = new Contract
                {
                    ServiceLevel = dto.ContractName
                }
            };

            return View(model);
        }

        // GET: ServiceRequests/Create
        public async Task<IActionResult> Create()
        {
            await LoadContractsDropdown();
            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ServiceRequestId,ContractId,Description,CostUsd,CostZar,Status,CreatedDate")] ServiceRequest serviceRequest)
        {
            if (!ModelState.IsValid)
            {
                await LoadContractsDropdown(serviceRequest.ContractId);
                return View(serviceRequest);
            }

            var dto = new CreateServiceRequestDto
            {
                ContractId = serviceRequest.ContractId,
                Description = serviceRequest.Description,
                CostUsd = serviceRequest.CostUsd,
                Status = serviceRequest.Status
            };

            var httpClient = CreateAuthorizedClient();
            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("api/ServiceRequests", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(errorText)
                    ? "Unable to create service request through the API."
                    : $"API error: {response.StatusCode} - {errorText}");

                await LoadContractsDropdown(serviceRequest.ContractId);
                return View(serviceRequest);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: ServiceRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync($"api/ServiceRequests/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = $"API error loading edit page: {response.StatusCode}";
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var dto = JsonSerializer.Deserialize<ServiceRequestDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (dto == null)
            {
                return NotFound();
            }

            var model = new ServiceRequest
            {
                ServiceRequestId = dto.ServiceRequestId,
                ContractId = dto.ContractId,
                Description = dto.Description,
                CostUsd = dto.CostUsd,
                CostZar = dto.CostZar,
                Status = Enum.TryParse<ServiceRequestStatus>(dto.Status, out var parsedStatus) ? parsedStatus : ServiceRequestStatus.Pending,
                CreatedDate = dto.CreatedDate
            };

            await LoadContractsDropdown(model.ContractId);
            return View(model);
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

            if (!ModelState.IsValid)
            {
                await LoadContractsDropdown(serviceRequest.ContractId);
                return View(serviceRequest);
            }

            var dto = new UpdateServiceRequestDto
            {
                ContractId = serviceRequest.ContractId,
                Description = serviceRequest.Description,
                CostUsd = serviceRequest.CostUsd,
                Status = serviceRequest.Status
            };

            var httpClient = CreateAuthorizedClient();
            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PutAsync($"api/ServiceRequests/{id}", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(errorText)
                    ? "Unable to update service request through the API."
                    : $"API error: {response.StatusCode} - {errorText}");

                await LoadContractsDropdown(serviceRequest.ContractId);
                return View(serviceRequest);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: ServiceRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync($"api/ServiceRequests/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = $"API error loading delete page: {response.StatusCode}";
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var dto = JsonSerializer.Deserialize<ServiceRequestDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (dto == null)
            {
                return NotFound();
            }

            var model = new ServiceRequest
            {
                ServiceRequestId = dto.ServiceRequestId,
                ContractId = dto.ContractId,
                Description = dto.Description,
                CostUsd = dto.CostUsd,
                CostZar = dto.CostZar,
                Status = Enum.TryParse<ServiceRequestStatus>(dto.Status, out var parsedStatus) ? parsedStatus : ServiceRequestStatus.Pending,
                CreatedDate = dto.CreatedDate,
                Contract = new Contract
                {
                    ServiceLevel = dto.ContractName
                }
            };

            return View(model);
        }

        // POST: ServiceRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.DeleteAsync($"api/ServiceRequests/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                TempData["Message"] = string.IsNullOrWhiteSpace(errorText)
                    ? "Unable to delete service request through the API."
                    : $"API error: {response.StatusCode} - {errorText}";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadContractsDropdown(int? selectedContractId = null)
        {
            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync("api/Contracts");

            var contracts = new List<Contract>();

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = $"API error loading contracts dropdown: {response.StatusCode}";
                ViewData["ContractId"] = new SelectList(contracts, "ContractId", "ServiceLevel", selectedContractId);
                return;
            }

            var json = await response.Content.ReadAsStringAsync();

            var contractDtos = JsonSerializer.Deserialize<List<ContractDto>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<ContractDto>();

            contracts = contractDtos
                .Where(c => c.Status.Equals("Active", StringComparison.OrdinalIgnoreCase)
                         || c.Status.Equals("Draft", StringComparison.OrdinalIgnoreCase))
                .Select(c => new Contract
                {
                    ContractId = c.ContractId,
                    ServiceLevel = c.ClientName + " - " + c.ServiceLevel
                })
                .ToList();

            ViewData["ContractId"] = new SelectList(contracts, "ContractId", "ServiceLevel", selectedContractId);
        }
    }
}