using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Application.DTOs.Course;

namespace TradingPlatform.Application.Interfaces;

public interface ICourseService
{
    Task<PagedResponse<CourseDto>> GetCoursesAsync(CourseFilterRequest filter);
    Task<CourseDetailDto?> GetCourseByIdAsync(int courseId);
    Task<CourseDto> CreateCourseAsync(int instructorId, CreateCourseRequest request);
    Task<CourseDto?> UpdateCourseAsync(int courseId, UpdateCourseRequest request);
    Task<bool> DeleteCourseAsync(int courseId);
    Task<List<string>> GetCategoriesAsync();

    // Module operations
    Task<ModuleDto> CreateModuleAsync(CreateModuleRequest request);
    Task<ModuleDto?> UpdateModuleAsync(int moduleId, CreateModuleRequest request);
    Task<bool> DeleteModuleAsync(int moduleId);

    // Lesson operations
    Task<LessonDto> CreateLessonAsync(CreateLessonRequest request);
    Task<LessonDto?> UpdateLessonAsync(int lessonId, CreateLessonRequest request);
    Task<bool> DeleteLessonAsync(int lessonId);
    Task<LessonDto?> GetLessonByIdAsync(int lessonId);
}
