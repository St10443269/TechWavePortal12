using TechWavePortal.Models;
using TechWavePortal.Services;

namespace TechWavePortal.Tests
{
    public class UnitTest1
    {
        [Fact]
        public async Task ConvertUsdToZarAsync_ReturnsCorrectAmount_WhenRateIsFallbackOrApiRate()
        {
            var httpClient = new HttpClient();
            var service = new ExchangeRateService(httpClient);

            decimal usdAmount = 100;

            decimal result = await service.ConvertUsdToZarAsync(usdAmount);

            Assert.True(result > 0);
        }

        [Fact]
        public void IsAllowedAgreementFile_ReturnsTrue_ForPdfFile()
        {
            var service = new FileValidationService();

            bool result = service.IsAllowedAgreementFile("contract.pdf");

            Assert.True(result);
        }

        [Fact]
        public void IsAllowedAgreementFile_ReturnsFalse_ForExeFile()
        {
            var service = new FileValidationService();

            bool result = service.IsAllowedAgreementFile("virus.exe");

            Assert.False(result);
        }

        [Fact]
        public void CanCreateServiceRequest_ReturnsFalse_ForExpiredContract()
        {
            var service = new ContractRuleService();

            var contract = new Contract
            {
                Status = ContractStatus.Expired
            };

            bool result = service.CanCreateServiceRequest(contract);

            Assert.False(result);
        }

        [Fact]
        public void CanCreateServiceRequest_ReturnsFalse_ForOnHoldContract()
        {
            var service = new ContractRuleService();

            var contract = new Contract
            {
                Status = ContractStatus.OnHold
            };

            bool result = service.CanCreateServiceRequest(contract);

            Assert.False(result);
        }

        [Fact]
        public void CanCreateServiceRequest_ReturnsTrue_ForActiveContract()
        {
            var service = new ContractRuleService();

            var contract = new Contract
            {
                Status = ContractStatus.Active
            };

            bool result = service.CanCreateServiceRequest(contract);

            Assert.True(result);
        }
    }
}