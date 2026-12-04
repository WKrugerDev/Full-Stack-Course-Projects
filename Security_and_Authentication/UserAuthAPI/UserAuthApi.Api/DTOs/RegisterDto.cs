using System.ComponentModel.DataAnnotations;
using UserAuthApi.Shared;


namespace UserAuthApi.Api.DTOs
{
    public class RegisterDto : UserBase
    {
        [Required]
        [MinLength(8)]
        [MaxLength(128)]
        public string Password { get; set; } = string.Empty;
        //Username from Userbase = login identifier
    }
}