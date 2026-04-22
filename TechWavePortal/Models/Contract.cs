using System.ComponentModel.DataAnnotations;
using TechWavePortal.Models;

namespace TechWavePortal.Models
{
    public class Contract
    {
        public int ContractId { get; set; }

        [Required]
        [Display(Name = "Client")]
        public int ClientId { get; set; }

        public Client? Client { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Required]
        public ContractStatus Status { get; set; }

        [Required]
        [Display(Name = "Service Level")]
        public string ServiceLevel { get; set; } = string.Empty;

        public string ContractDisplayName
        {
            get
            {
                return $"{Client?.Name} - {ServiceLevel}";
            }
        }

        [Display(Name = "Signed Agreement File")]
        public string? SignedAgreementFileName { get; set; }

        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }

    public enum ContractStatus
    {
        Draft,
        Active,
        Expired,
        OnHold
    }
}