using TradingPlatform.Domain.Common;
using TradingPlatform.Domain.Enums;

namespace TradingPlatform.Domain.Entities;

public class LiveClass : BaseEntity
{
    public int? CourseId { get; set; }
    public int InstructorId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ScheduledDate { get; set; }
    public int DurationMinutes { get; set; }
    public string? MeetingUrl { get; set; }
    public string? RecordingUrl { get; set; }
    public LiveClassStatus Status { get; set; } = LiveClassStatus.Scheduled;

    // Navigation properties
    public virtual Course? Course { get; set; }
    public virtual User Instructor { get; set; } = null!;
}
