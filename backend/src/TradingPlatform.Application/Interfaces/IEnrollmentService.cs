using TradingPlatform.Application.DTOs.Enrollment;

namespace TradingPlatform.Application.Interfaces;

public interface IEnrollmentService
{
    Task<EnrollmentDto> EnrollAsync(int userId, int courseId);
    Task<List<EnrollmentDto>> GetUserEnrollmentsAsync(int userId);
    Task<EnrollmentDto?> GetEnrollmentAsync(int userId, int courseId);
    Task<bool> IsEnrolledAsync(int userId, int courseId);
    Task<UserProgressDto> UpdateProgressAsync(int userId, UpdateProgressRequest request);
    Task<List<UserProgressDto>> GetCourseProgressAsync(int userId, int courseId);
    Task<List<ContinueWatchingDto>> GetContinueWatchingAsync(int userId, int limit = 5);
    Task RecalculateCourseProgressAsync(int userId, int courseId);
}
