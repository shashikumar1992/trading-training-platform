using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; } = false;
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByToken { get; set; }

    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;
}
