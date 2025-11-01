using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class ActorDto
    {
        public int? ActorId { get; set; } // for GET, PUT, DELETE only

        [Required]
        [MaxLength(45)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(45)]
        public string LastName { get; set; } = string.Empty;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
