using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace UPP.Models
{
    public class Client
    {
        [Key, Required] public int IdRole { get; set; }
        
        public string? Name { get; set; }
        [Required, StringLength(50)]

        public string? Login { get; set; }
        [Required, StringLength(50)]

        public string? Password { get; set; }
        [Required,StringLength(50)]

        public DateOnly Birthdate { get; set; }
        
        public int? Expirience { get; set; }
        [StringLength(10)]

        public string? Email { get; set; }
        [StringLength(100)]

        public string? PhoneNumber { get; set; }
        [StringLength(12)]

        public ICollection<Client>? clients { get; set; }
    }
}
