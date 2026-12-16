using Test.Dtos.Wells;

namespace Test.Dtos.Platforms
{
    public class GetPlatformActualDto
    {
        public int Id { get; set; }
        public string UniqueName { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<GetWellActualDto> Wells { get; set; } = new List<GetWellActualDto>();
    }
}
