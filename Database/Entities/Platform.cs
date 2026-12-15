using System.ComponentModel.DataAnnotations;

namespace Test.Database.Entities
{
    public class Platform : AuditableEntity
    {
        [Key]
        public int Id { get; set; }
        public required string UniqueName { get; set; }
        public ICollection<Well> Wells { get; set; } = null!;
    }
}
