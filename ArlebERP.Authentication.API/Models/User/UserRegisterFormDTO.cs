using System.ComponentModel.DataAnnotations;

namespace ArlebERP.Authentication.API.Models.User
{
    public class UserRegisterFormDTO
    {
        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;
    }
}
