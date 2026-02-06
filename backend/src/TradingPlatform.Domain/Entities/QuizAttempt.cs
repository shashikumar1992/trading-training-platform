using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class QuizAttempt : BaseEntity
{
    public int UserId { get; set; }
    public int QuizId { get; set; }
    public decimal Score { get; set; }
    public string Answers { get; set; } = "[]"; // JSON array of answers
    public bool IsPassed { get; set; }
    public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
    public int TimeTakenSeconds { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Quiz Quiz { get; set; } = null!;
}
