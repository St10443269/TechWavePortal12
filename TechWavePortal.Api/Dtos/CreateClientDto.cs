using System.ComponentModel.DataAnnotations;

namespace TechWavePortal.Api.Dtos
{
    public class CreateClientDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string ContactDetails { get; set; } = string.Empty;

        [Required]
        public string Region { get; set; } = string.Empty;
    }
}