using TradingPlatform.Domain.Enums;

namespace TradingPlatform.Application.DTOs.LiveClass;

public class LiveClassDto
{
    public int Id { get; set; }
    public int? CourseId { get; set; }
    public string? CourseTitle { get; set; }
    public int InstructorId { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ScheduledDate { get; set; }
    public int DurationMinutes { get; set; }
    public string? MeetingUrl { get; set; }
    public string? RecordingUrl { get; set; }
    public LiveClassStatus Status { get; set; }
}

public class CreateLiveClassRequest
{
    public int? CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ScheduledDate { get; set; }
    public int DurationMinutes { get; set; }
}

public class UpdateLiveClassRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public int? DurationMinutes { get; set; }
    public LiveClassStatus? Status { get; set; }
    public string? MeetingUrl { get; set; }
    public string? RecordingUrl { get; set; }
}

public class JoinClassResponse
{
    public string MeetingUrl { get; set; } = string.Empty;
    public string? JoinToken { get; set; }
}
