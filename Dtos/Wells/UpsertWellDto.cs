using System.ComponentModel.DataAnnotations;

namespace Test.Dtos.Wells
{
    public class UpsertWellDto
    {
        [Required]
        public string UniqueName { get; set; } = string.Empty;

        [Required]
        [Range(-90, 90)]
        public decimal Latitude { get; set; }

        [Required]
        [Range(-180, 180)]
        public decimal Longitude { get; set; }
    }
}