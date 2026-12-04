namespace UserAuthApi.Api.DTOs
{

public class AuthResponseDto
{
    public string Message { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Token { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
}
}