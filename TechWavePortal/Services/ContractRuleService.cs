using TechWavePortal.Models;

namespace TechWavePortal.Services
{
    public class ContractRuleService
    {
        public bool CanCreateServiceRequest(Contract contract)
        {
            return contract.Status != ContractStatus.Expired &&
                   contract.Status != ContractStatus.OnHold;
        }
    }
}