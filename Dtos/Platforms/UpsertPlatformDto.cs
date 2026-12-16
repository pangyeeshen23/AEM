using System.ComponentModel.DataAnnotations;
using Test.Dtos.Wells;

namespace Test.Dtos.Platforms
{
    public class UpsertPlatformDto
    {
        [Required]
        public string UniqueName { get; set; } = string.Empty;

        [Required]
        [Range(-90, 90)]
        public decimal Latitude { get; set; }

        [Required]
        [Range(-180, 180)]
        public decimal Longitude { get; set; }

        public List<UpsertWellDto> Wells { get; set; } = new List<UpsertWellDto>();
    }
}
