namespace Test.Dtos.Wells
{
    public class GetWellDummyDto
    {
        public int Id { get; set; }
        public string UniqueName { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime LastUpdateAt { get; set; }  
    }
}
