using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class Lesson : BaseEntity
{
    public int ModuleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }
    public string? Content { get; set; }
    public int DurationMinutes { get; set; }
    public int SequenceOrder { get; set; }
    public bool IsPreview { get; set; } = false;
    public string? ResourcesUrl { get; set; }

    // Navigation properties
    public virtual Module Module { get; set; } = null!;
    public virtual ICollection<UserProgress> UserProgress { get; set; } = new List<UserProgress>();
    public virtual Quiz? Quiz { get; set; }
}
