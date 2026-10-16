using UserAuthApi.Shared; 

namespace UserAuthApi.Api.DTOs
{
    public class RegisterDto : UserBase
    {
        public string Password { get; set; } = string.Empty;
        //Username from Userbase = login identifier
    }
}