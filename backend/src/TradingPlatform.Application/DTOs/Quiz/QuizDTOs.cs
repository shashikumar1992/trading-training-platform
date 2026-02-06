namespace TradingPlatform.Application.DTOs.Quiz;

public class QuizDto
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<QuestionDto> Questions { get; set; } = new();
    public int PassingScore { get; set; }
    public int DurationMinutes { get; set; }
}

public class QuestionDto
{
    public int QuestionNumber { get; set; }
    public string Question { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public int CorrectAnswer { get; set; } // Index of correct option
    public string? Explanation { get; set; }
}

public class CreateQuizRequest
{
    public int LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<QuestionDto> Questions { get; set; } = new();
    public int PassingScore { get; set; } = 70;
    public int DurationMinutes { get; set; } = 15;
}

public class SubmitQuizRequest
{
    public int QuizId { get; set; }
    public List<AnswerDto> Answers { get; set; } = new();
    public int TimeTakenSeconds { get; set; }
}

public class AnswerDto
{
    public int QuestionNumber { get; set; }
    public int SelectedOption { get; set; }
}

public class QuizResultDto
{
    public int AttemptId { get; set; }
    public int QuizId { get; set; }
    public string QuizTitle { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public bool IsPassed { get; set; }
    public int PassingScore { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int TimeTakenSeconds { get; set; }
    public DateTime AttemptedAt { get; set; }
    public List<QuestionResultDto> QuestionResults { get; set; } = new();
}

public class QuestionResultDto
{
    public int QuestionNumber { get; set; }
    public string Question { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public int SelectedOption { get; set; }
    public int CorrectOption { get; set; }
    public bool IsCorrect { get; set; }
    public string? Explanation { get; set; }
}

public class QuizAttemptDto
{
    public int Id { get; set; }
    public int QuizId { get; set; }
    public string QuizTitle { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public bool IsPassed { get; set; }
    public DateTime AttemptedAt { get; set; }
    public int TimeTakenSeconds { get; set; }
}
