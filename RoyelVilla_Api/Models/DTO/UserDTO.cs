using System.ComponentModel.DataAnnotations;

namespace RoyelVilla_Api.Models.DTO
{
    public class UserDTO
    {
        [Required]
        public int Id { get; set; }
        public string Email { get; set; } = default!;
        public  string Name { get; set; } = default!;
        public  string Role { get; set; } = default!;
    }
}
