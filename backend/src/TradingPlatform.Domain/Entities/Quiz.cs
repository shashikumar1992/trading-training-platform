using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class Quiz : BaseEntity
{
    public int LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Questions { get; set; } = "[]"; // JSON array of questions
    public int PassingScore { get; set; } = 70;
    public int DurationMinutes { get; set; } = 15;

    // Navigation properties
    public virtual Lesson Lesson { get; set; } = null!;
    public virtual ICollection<QuizAttempt> Attempts { get; set; } = new List<QuizAttempt>();
}
