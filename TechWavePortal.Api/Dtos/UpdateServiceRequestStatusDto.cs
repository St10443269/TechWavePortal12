using System.ComponentModel.DataAnnotations;
using TechWavePortal.Api.Models;

namespace TechWavePortal.Api.Dtos
{
    public class UpdateServiceRequestStatusDto
    {
        [Required]
        public ServiceRequestStatus Status { get; set; }
    }
}