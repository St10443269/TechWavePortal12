using System.ComponentModel.DataAnnotations;
using TechWavePortal.Api.Models;

namespace TechWavePortal.Api.Dtos
{
    public class CreateServiceRequestDto
    {
        [Required]
        public int ContractId { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal CostUsd { get; set; }

        [Required]
        public ServiceRequestStatus Status { get; set; }
    }
}