using TradingPlatform.Application.DTOs.LiveClass;

namespace TradingPlatform.Application.Interfaces;

public interface ILiveClassService
{
    Task<List<LiveClassDto>> GetUpcomingClassesAsync(int? courseId = null);
    Task<LiveClassDto?> GetClassByIdAsync(int classId);
    Task<LiveClassDto> CreateClassAsync(int instructorId, CreateLiveClassRequest request);
    Task<LiveClassDto?> UpdateClassAsync(int classId, UpdateLiveClassRequest request);
    Task<bool> DeleteClassAsync(int classId);
    Task<JoinClassResponse> JoinClassAsync(int userId, int classId);
    Task<List<LiveClassDto>> GetInstructorClassesAsync(int instructorId);
}
