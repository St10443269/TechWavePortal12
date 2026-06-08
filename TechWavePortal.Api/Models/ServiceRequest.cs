using System.ComponentModel.DataAnnotations;

namespace TechWavePortal.Api.Models
{
    public class ServiceRequest
    {
        public int ServiceRequestId { get; set; }

        [Required]
        [Display(Name = "Contract")]
        public int ContractId { get; set; }

        public Contract? Contract { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Cost in USD")]
        public decimal CostUsd { get; set; }

        [Display(Name = "Cost in ZAR")]
        public decimal CostZar { get; set; }

        [Required]
        public ServiceRequestStatus Status { get; set; }

        [Display(Name = "Date Created")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public enum ServiceRequestStatus
    {
        Pending,
        InProgress,
        Completed,
        Cancelled
    }
}