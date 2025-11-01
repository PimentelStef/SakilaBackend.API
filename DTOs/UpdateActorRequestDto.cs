using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class UpdateActorRequestDto
    {

        [Required, MaxLength(50)]
        public string FirstName { get; set; }

        [Required, MaxLength(50)]
        public string LastName { get; set; }
    }
}

