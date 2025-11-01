using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class UpdateCustomerRequestDto
    {
        [Required, MaxLength(45)]
        public string FirstName { get; set; }

        [Required, MaxLength(45)]
        public string LastName { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string Active { get; set; } = "Y";
    }
}