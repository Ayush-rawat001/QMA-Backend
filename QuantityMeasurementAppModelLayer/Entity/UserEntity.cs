using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuantityMeasurementAppModelLayer.Entity
{
    [Table("User")]
    public class UserEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? UserName { get; set; }

        public string? Password { get; set; }   // nullable for Google-only users

        public string? Email { get; set; }      // populated from Google token

        public string? GoogleId { get; set; }   // Google Subject ID

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
