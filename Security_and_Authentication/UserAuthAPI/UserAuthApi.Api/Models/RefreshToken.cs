namespace UserAuthApi.Api.Models
{
    public class RefreshToken
    {
        public int Id { get; set; }

        //Owner of the token (foreign key to AspNetUsers.Id)
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        //SHA-256 hash (hex, 64 chars). The raw token is never stored.
        public string TokenHash { get; set; } = string.Empty;
        
        public DateTime Created { get; set; }
        public DateTime Expires { get; set; }
        public DateTime? Revoked { get; set; }

        //Audit and rotation information
        public string? CreatedByIp { get; set; }
        public string? RevokedByIp { get; set; }
        public string? ReplacedByTokenHash { get; set; }

        public bool IsExpired => DateTime.UtcNow >= Expires;
        public bool IsActive => Revoked == null && !IsExpired;
    }

}