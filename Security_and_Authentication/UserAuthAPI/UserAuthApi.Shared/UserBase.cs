using System.ComponentModel.DataAnnotations;

namespace UserAuthApi.Shared;

public class UserBase
{
    [MaxLength(50)]
    public string? Username { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Surname { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? DisplayName { get; set; }
}
