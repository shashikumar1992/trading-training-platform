using TradingPlatform.Application.DTOs.Quiz;

namespace TradingPlatform.Application.Interfaces;

public interface IQuizService
{
    Task<QuizDto?> GetQuizByLessonIdAsync(int lessonId);
    Task<QuizDto> CreateQuizAsync(CreateQuizRequest request);
    Task<QuizDto?> UpdateQuizAsync(int quizId, CreateQuizRequest request);
    Task<bool> DeleteQuizAsync(int quizId);
    Task<QuizResultDto> SubmitQuizAsync(int userId, SubmitQuizRequest request);
    Task<List<QuizAttemptDto>> GetUserAttemptsAsync(int userId, int quizId);
    Task<QuizResultDto?> GetAttemptResultAsync(int attemptId);
}
