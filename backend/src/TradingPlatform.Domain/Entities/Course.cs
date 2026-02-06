using TradingPlatform.Domain.Common;
using TradingPlatform.Domain.Enums;

namespace TradingPlatform.Domain.Entities;

public class Course : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public int InstructorId { get; set; }
    public string? Category { get; set; }
    public CourseLevel Level { get; set; } = CourseLevel.Beginner;
    public decimal Price { get; set; }
    public int DurationHours { get; set; }
    public bool IsPublished { get; set; } = false;
    public string? WhatYouWillLearn { get; set; }
    public string? Requirements { get; set; }

    // Navigation properties
    public virtual User Instructor { get; set; } = null!;
    public virtual ICollection<Module> Modules { get; set; } = new List<Module>();
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public virtual ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
    public virtual ICollection<LiveClass> LiveClasses { get; set; } = new List<LiveClass>();
}
