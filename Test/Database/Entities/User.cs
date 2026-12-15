using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Test.Database.Entities
{
    public class User : AuditableEntity
    {
        [Key]
        public Guid Id { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }

    }
}
