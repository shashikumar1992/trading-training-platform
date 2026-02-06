namespace TradingPlatform.Application.DTOs.Enrollment;

public class EnrollmentDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string? CourseThumbnail { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public DateTime EnrolledDate { get; set; }
    public decimal ProgressPercentage { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedDate { get; set; }
    public int TotalLessons { get; set; }
    public int CompletedLessons { get; set; }
}

public class EnrollRequest
{
    public int CourseId { get; set; }
}

public class UserProgressDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int LessonId { get; set; }
    public string LessonTitle { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int LastPositionSeconds { get; set; }
    public DateTime LastAccessed { get; set; }
}

public class UpdateProgressRequest
{
    public int LessonId { get; set; }
    public int PositionSeconds { get; set; }
    public bool MarkComplete { get; set; }
}

public class ContinueWatchingDto
{
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string? CourseThumbnail { get; set; }
    public int LessonId { get; set; }
    public string LessonTitle { get; set; } = string.Empty;
    public int LastPositionSeconds { get; set; }
    public int LessonDurationMinutes { get; set; }
    public decimal CourseProgress { get; set; }
}
