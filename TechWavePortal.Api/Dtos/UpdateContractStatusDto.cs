using System.ComponentModel.DataAnnotations;
using TechWavePortal.Api.Models;

namespace TechWavePortal.Api.Dtos
{
    public class UpdateContractStatusDto
    {
        [Required]
        public ContractStatus Status { get; set; }
    }
}