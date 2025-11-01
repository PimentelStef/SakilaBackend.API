using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class AddCategoryRequestDto
    {
        [Required, MaxLength(25)]
        public string Name { get; set; }
    }
}
