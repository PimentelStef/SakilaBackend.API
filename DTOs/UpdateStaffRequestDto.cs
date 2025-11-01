using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class UpdateStaffRequestDto
    {
        [Required, MaxLength(45)]
        public string FirstName { get; set; }

        [Required, MaxLength(45)]
        public string LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public int StoreId { get; set; }

        [Required, MaxLength(16)]
        public string Username { get; set; }

        public bool Active { get; set; } = true;
    }
}