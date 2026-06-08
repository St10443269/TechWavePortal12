using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Xunit;

namespace TechWavePortal.Tests
{
    public class ApiIntegrationTests
    {
        private readonly HttpClient _httpClient;

        public ApiIntegrationTests()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7252/")
            };
        }

        [Fact]
        public async Task Login_ReturnsToken_WhenCredentialsAreValid()
        {
            var loginRequest = new
            {
                username = "admin",
                password = "Password123!"
            };

            var json = JsonSerializer.Serialize(loginRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/Auth/login", content);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseBody = await response.Content.ReadAsStringAsync();
            Assert.False(string.IsNullOrWhiteSpace(responseBody));
            Assert.Contains("token", responseBody, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task GetClients_ReturnsUnauthorized_WithoutToken()
        {
            var response = await _httpClient.GetAsync("api/Clients");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetClients_ReturnsOk_WithValidToken()
        {
            var token = await GetJwtTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/Clients");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseBody = await response.Content.ReadAsStringAsync();
            Assert.False(string.IsNullOrWhiteSpace(responseBody));
        }

        [Fact]
        public async Task GetContracts_ReturnsOk_WithValidToken()
        {
            var token = await GetJwtTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/Contracts");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseBody = await response.Content.ReadAsStringAsync();
            Assert.False(string.IsNullOrWhiteSpace(responseBody));
        }

        [Fact]
        public async Task GetServiceRequests_ReturnsOk_WithValidToken()
        {
            var token = await GetJwtTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/ServiceRequests");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseBody = await response.Content.ReadAsStringAsync();
            Assert.False(string.IsNullOrWhiteSpace(responseBody));
        }

        private async Task<string> GetJwtTokenAsync()
        {
            var loginRequest = new
            {
                username = "admin",
                password = "Password123!"
            };

            var json = JsonSerializer.Serialize(loginRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/Auth/login", content);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(responseBody);
            var token = document.RootElement.GetProperty("token").GetString();

            return token ?? throw new Exception("JWT token was null.");
        }
    }
}