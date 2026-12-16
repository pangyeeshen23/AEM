using System.ComponentModel.DataAnnotations;

namespace Test.Dtos.Wells
{
    public class GetWellActualDto
    {
        public int Id { get; set; }
        public string UniqueName { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime CreatedAt { get; set; }  
        public DateTime UpdatedAt { get; set; }
    }
}
