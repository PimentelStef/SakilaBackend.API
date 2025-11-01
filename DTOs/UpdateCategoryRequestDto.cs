using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class UpdateCategoryRequestDto
    {

        [Required, MaxLength(25)]
        public string Name { get; set; }
    }
}
