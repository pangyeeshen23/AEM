using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Test.Database.Entities
{
    [Index(nameof(UniqueName), IsUnique = true)]
    public class Platform : AuditableEntity
    {
        [Key]
        public int Id { get; set; }
        public required string UniqueName { get; set; }

        [Precision(18, 6)]
        public required decimal Latitude { get; set; }

        [Precision(18, 6)]
        public required decimal Longitude { get; set; }

        public virtual ICollection<Well> Wells { get; set; } = new List<Well>();
    }
}
