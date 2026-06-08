using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TechWavePortal.Dtos;
using TechWavePortal.Models;

namespace TechWavePortal.Controllers
{
    public class ContractsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ContractsController(IHttpClientFactory httpClientFactory, IWebHostEnvironment webHostEnvironment)
        {
            _httpClientFactory = httpClientFactory;
            _webHostEnvironment = webHostEnvironment;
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

        // GET: Contracts
        public async Task<IActionResult> Index()
        {
            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync("api/Contracts");

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<Contract>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var contractDtos = JsonSerializer.Deserialize<List<ContractDto>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<ContractDto>();

            var contracts = contractDtos.Select(c => new Contract
            {
                ContractId = c.ContractId,
                ClientId = c.ClientId,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Status = Enum.TryParse<ContractStatus>(c.Status, out var status) ? status : ContractStatus.Draft,
                ServiceLevel = c.ServiceLevel,
                SignedAgreementFileName = c.SignedAgreementFileName,
                Client = new Client
                {
                    Name = c.ClientName
                }
            }).ToList();

            return View(contracts);
        }

        // GET: Contracts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync($"api/Contracts/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var contractDto = JsonSerializer.Deserialize<ContractDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (contractDto == null)
            {
                return NotFound();
            }

            var model = new Contract
            {
                ContractId = contractDto.ContractId,
                ClientId = contractDto.ClientId,
                StartDate = contractDto.StartDate,
                EndDate = contractDto.EndDate,
                Status = Enum.TryParse<ContractStatus>(contractDto.Status, out var status) ? status : ContractStatus.Draft,
                ServiceLevel = contractDto.ServiceLevel,
                SignedAgreementFileName = contractDto.SignedAgreementFileName,
                Client = new Client
                {
                    Name = contractDto.ClientName
                }
            };

            return View(model);
        }

        // GET: Contracts/Create
        public async Task<IActionResult> Create()
        {
            await LoadClientsDropdown();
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

            if (!ModelState.IsValid)
            {
                await LoadClientsDropdown(contract.ClientId);
                return View(contract);
            }

            if (signedAgreementFile != null && signedAgreementFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "agreements");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid() + "_" + Path.GetFileName(signedAgreementFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await signedAgreementFile.CopyToAsync(fileStream);
                }

                contract.SignedAgreementFileName = uniqueFileName;
            }

            var createDto = new CreateContractDto
            {
                ClientId = contract.ClientId,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status,
                ServiceLevel = contract.ServiceLevel,
                SignedAgreementFileName = contract.SignedAgreementFileName
            };

            var httpClient = CreateAuthorizedClient();
            var json = JsonSerializer.Serialize(createDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("api/Contracts", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty,
                    string.IsNullOrWhiteSpace(errorText)
                        ? "Unable to create contract through the API."
                        : $"API error: {response.StatusCode} - {errorText}");
                await LoadClientsDropdown(contract.ClientId);
                return View(contract);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Contracts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync($"api/Contracts/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var contractDto = JsonSerializer.Deserialize<ContractDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (contractDto == null)
            {
                return NotFound();
            }

            var model = new Contract
            {
                ContractId = contractDto.ContractId,
                ClientId = contractDto.ClientId,
                StartDate = contractDto.StartDate,
                EndDate = contractDto.EndDate,
                Status = Enum.TryParse<ContractStatus>(contractDto.Status, out var status) ? status : ContractStatus.Draft,
                ServiceLevel = contractDto.ServiceLevel,
                SignedAgreementFileName = contractDto.SignedAgreementFileName
            };

            await LoadClientsDropdown(model.ClientId);
            return View(model);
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

            if (signedAgreementFile != null && signedAgreementFile.Length > 0)
            {
                var extension = Path.GetExtension(signedAgreementFile.FileName).ToLower();

                if (extension != ".pdf")
                {
                    ModelState.AddModelError("SignedAgreementFileName", "Only PDF files are allowed for signed agreements.");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadClientsDropdown(contract.ClientId);
                return View(contract);
            }

            var httpClient = CreateAuthorizedClient();
            var existingResponse = await httpClient.GetAsync($"api/Contracts/{id}");

            if (!existingResponse.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var existingJson = await existingResponse.Content.ReadAsStringAsync();
            var existingContract = JsonSerializer.Deserialize<ContractDto>(existingJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (existingContract == null)
            {
                return NotFound();
            }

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

                var uniqueFileName = Guid.NewGuid() + "_" + Path.GetFileName(signedAgreementFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await signedAgreementFile.CopyToAsync(fileStream);
                }

                contract.SignedAgreementFileName = uniqueFileName;
            }

            var updateDto = new UpdateContractDto
            {
                ClientId = contract.ClientId,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status,
                ServiceLevel = contract.ServiceLevel,
                SignedAgreementFileName = contract.SignedAgreementFileName
            };

            var json = JsonSerializer.Serialize(updateDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PutAsync($"api/Contracts/{id}", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty,
                    string.IsNullOrWhiteSpace(errorText)
                        ? "Unable to update contract through the API."
                        : $"API error: {response.StatusCode} - {errorText}");
                await LoadClientsDropdown(contract.ClientId);
                return View(contract);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Contracts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync($"api/Contracts/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var contractDto = JsonSerializer.Deserialize<ContractDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (contractDto == null)
            {
                return NotFound();
            }

            var model = new Contract
            {
                ContractId = contractDto.ContractId,
                ClientId = contractDto.ClientId,
                StartDate = contractDto.StartDate,
                EndDate = contractDto.EndDate,
                Status = Enum.TryParse<ContractStatus>(contractDto.Status, out var status) ? status : ContractStatus.Draft,
                ServiceLevel = contractDto.ServiceLevel,
                SignedAgreementFileName = contractDto.SignedAgreementFileName,
                Client = new Client
                {
                    Name = contractDto.ClientName
                }
            };

            return View(model);
        }

        // POST: Contracts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var httpClient = CreateAuthorizedClient();

            var getResponse = await httpClient.GetAsync($"api/Contracts/{id}");
            if (getResponse.IsSuccessStatusCode)
            {
                var json = await getResponse.Content.ReadAsStringAsync();
                var contractDto = JsonSerializer.Deserialize<ContractDto>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (contractDto != null && !string.IsNullOrEmpty(contractDto.SignedAgreementFileName))
                {
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "agreements", contractDto.SignedAgreementFileName);

                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
            }

            var response = await httpClient.DeleteAsync($"api/Contracts/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                TempData["Message"] = string.IsNullOrWhiteSpace(errorText)
                    ? "Unable to delete contract through the API."
                    : $"API error: {response.StatusCode} - {errorText}";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DownloadAgreement(int id)
        {
            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync($"api/Contracts/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var contractDto = JsonSerializer.Deserialize<ContractDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (contractDto == null || string.IsNullOrEmpty(contractDto.SignedAgreementFileName))
            {
                return NotFound();
            }

            var filePath = Path.Combine(
                _webHostEnvironment.WebRootPath,
                "uploads",
                "agreements",
                contractDto.SignedAgreementFileName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/pdf", contractDto.SignedAgreementFileName);
        }

        private async Task LoadClientsDropdown(int? selectedClientId = null)
        {
            var httpClient = CreateAuthorizedClient();
            var response = await httpClient.GetAsync("api/Clients");

            var clients = new List<Client>();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();

                var clientDtos = JsonSerializer.Deserialize<List<ClientDto>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<ClientDto>();

                clients = clientDtos.Select(c => new Client
                {
                    ClientId = c.ClientId,
                    Name = c.Name
                }).ToList();
            }

            ViewData["ClientId"] = new SelectList(clients, "ClientId", "Name", selectedClientId);
        }
    }
}