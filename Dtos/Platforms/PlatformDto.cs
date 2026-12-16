using System.ComponentModel.DataAnnotations;

namespace Test.Dtos.Platforms
{
    public class PlatformDto
    {
        [Required]
        public string UniqueName { get; set; } = string.Empty;

        [Required]
        public decimal Latitude { get; set; }

        [Required]
        public decimal Longitude { get; set; }
    }
}
