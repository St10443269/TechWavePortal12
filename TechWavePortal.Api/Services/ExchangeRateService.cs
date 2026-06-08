using System.Text.Json;

namespace TechWavePortal.Api.Services
{
    public class ExchangeRateService
    {
        private readonly HttpClient _httpClient;

        public ExchangeRateService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> ConvertUsdToZarAsync(decimal usdAmount)
        {
            var rate = await GetUsdToZarRateAsync();
            return Math.Round(usdAmount * rate, 2);
        }

        public async Task<decimal> GetUsdToZarRateAsync()
        {
            var url = "https://open.er-api.com/v6/latest/USD";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return 18.00m;
            }

            var json = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            if (root.TryGetProperty("rates", out var rates) &&
                rates.TryGetProperty("ZAR", out var zarRate))
            {
                return zarRate.GetDecimal();
            }

            return 18.00m;
        }
    }
}