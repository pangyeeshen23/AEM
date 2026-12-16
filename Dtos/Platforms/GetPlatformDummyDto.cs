namespace Test.Dtos.Platforms
{
    public class GetPlatformDummyDto
    {
        public int Id { get; set; }
        public string UniqueName { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime LastUpdateAt { get; set; }

        public List<GetWellDummyDto> Wells { get; set; } = new List<GetWellDummyDto>();

        public class GetWellDummyDto
        {
            public int Id { get; set; }
            public string UniqueName { get; set; } = string.Empty;
            public decimal Latitude { get; set; }
            public decimal Longitude { get; set; }
            public DateTime LastUpdateAt { get; set; }
        }
    }
}
