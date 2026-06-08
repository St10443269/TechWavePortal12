using System.ComponentModel.DataAnnotations;
using TechWavePortal.Api.Models;

namespace TechWavePortal.Api.Dtos
{
    public class UpdateContractDto
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public ContractStatus Status { get; set; }

        [Required]
        public string ServiceLevel { get; set; } = string.Empty;

        public string? SignedAgreementFileName { get; set; }
    }
}