using System.ComponentModel.DataAnnotations;

namespace UserAuthApi.Api.DTOs
{
    public class LoginDto
    {
        [Required]
        [MaxLength(256)]
        public string UsernameOrEmail { get; set; } = string.Empty;
        [Required]
        [MaxLength(128)]
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; } = false;
    }
}