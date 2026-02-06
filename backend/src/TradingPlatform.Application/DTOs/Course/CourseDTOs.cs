using TradingPlatform.Domain.Enums;

namespace TradingPlatform.Application.DTOs.Course;

public class CourseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public int InstructorId { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public string? Category { get; set; }
    public CourseLevel Level { get; set; }
    public decimal Price { get; set; }
    public int DurationHours { get; set; }
    public bool IsPublished { get; set; }
    public string? WhatYouWillLearn { get; set; }
    public string? Requirements { get; set; }
    public int TotalModules { get; set; }
    public int TotalLessons { get; set; }
    public int EnrollmentCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CourseDetailDto : CourseDto
{
    public List<ModuleDto> Modules { get; set; } = new();
}

public class CreateCourseRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? Category { get; set; }
    public CourseLevel Level { get; set; }
    public decimal Price { get; set; }
    public int DurationHours { get; set; }
    public string? WhatYouWillLearn { get; set; }
    public string? Requirements { get; set; }
}

public class UpdateCourseRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? Category { get; set; }
    public CourseLevel? Level { get; set; }
    public decimal? Price { get; set; }
    public int? DurationHours { get; set; }
    public string? WhatYouWillLearn { get; set; }
    public string? Requirements { get; set; }
    public bool? IsPublished { get; set; }
}

public class ModuleDto
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SequenceOrder { get; set; }
    public List<LessonDto> Lessons { get; set; } = new();
}

public class CreateModuleRequest
{
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SequenceOrder { get; set; }
}

public class LessonDto
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }
    public string? Content { get; set; }
    public int DurationMinutes { get; set; }
    public int SequenceOrder { get; set; }
    public bool IsPreview { get; set; }
    public string? ResourcesUrl { get; set; }
    public bool HasQuiz { get; set; }
}

public class CreateLessonRequest
{
    public int ModuleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }
    public string? Content { get; set; }
    public int DurationMinutes { get; set; }
    public int SequenceOrder { get; set; }
    public bool IsPreview { get; set; }
    public string? ResourcesUrl { get; set; }
}

public class CourseFilterRequest
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public CourseLevel? Level { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SortBy { get; set; } = "CreatedAt";
    public bool SortDescending { get; set; } = true;
}
