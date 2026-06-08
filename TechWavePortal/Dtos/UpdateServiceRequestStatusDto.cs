using System.ComponentModel.DataAnnotations;
using TechWavePortal.Models;

namespace TechWavePortal.Dtos
{
    public class UpdateServiceRequestStatusDto
    {
        [Required]
        public ServiceRequestStatus Status { get; set; }
    }
}