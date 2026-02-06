using AutoMapper;
using TradingPlatform.Application.DTOs.Auth;
using TradingPlatform.Application.DTOs.Course;
using TradingPlatform.Application.DTOs.Enrollment;
using TradingPlatform.Application.DTOs.Forum;
using TradingPlatform.Application.DTOs.LiveClass;
using TradingPlatform.Application.DTOs.Payment;
using TradingPlatform.Application.DTOs.Quiz;
using TradingPlatform.Application.DTOs.Trading;
using TradingPlatform.Application.Interfaces;
using TradingPlatform.Domain.Entities;

namespace TradingPlatform.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>();
        CreateMap<RegisterRequest, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

        // Course mappings
        CreateMap<Course, CourseDto>()
            .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor.FullName))
            .ForMember(dest => dest.TotalModules, opt => opt.MapFrom(src => src.Modules.Count))
            .ForMember(dest => dest.TotalLessons, opt => opt.MapFrom(src => src.Modules.SelectMany(m => m.Lessons).Count()))
            .ForMember(dest => dest.EnrollmentCount, opt => opt.MapFrom(src => src.Enrollments.Count));

        CreateMap<Course, CourseDetailDto>()
            .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor.FullName))
            .ForMember(dest => dest.TotalModules, opt => opt.MapFrom(src => src.Modules.Count))
            .ForMember(dest => dest.TotalLessons, opt => opt.MapFrom(src => src.Modules.SelectMany(m => m.Lessons).Count()))
            .ForMember(dest => dest.EnrollmentCount, opt => opt.MapFrom(src => src.Enrollments.Count));

        CreateMap<CreateCourseRequest, Course>();

        // Module mappings
        CreateMap<Module, ModuleDto>();
        CreateMap<CreateModuleRequest, Module>();

        // Lesson mappings
        CreateMap<Lesson, LessonDto>()
            .ForMember(dest => dest.HasQuiz, opt => opt.MapFrom(src => src.Quiz != null));
        CreateMap<CreateLessonRequest, Lesson>();

        // Enrollment mappings
        CreateMap<Enrollment, EnrollmentDto>()
            .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course.Title))
            .ForMember(dest => dest.CourseThumbnail, opt => opt.MapFrom(src => src.Course.ThumbnailUrl))
            .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Course.Instructor.FullName))
            .ForMember(dest => dest.TotalLessons, opt => opt.MapFrom(src => src.Course.Modules.SelectMany(m => m.Lessons).Count()));

        CreateMap<UserProgress, UserProgressDto>()
            .ForMember(dest => dest.LessonTitle, opt => opt.MapFrom(src => src.Lesson.Title));

        // Payment mappings
        CreateMap<Payment, PaymentDto>()
            .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : null));

        // Quiz mappings
        CreateMap<Quiz, QuizDto>()
            .ForMember(dest => dest.Questions, opt => opt.Ignore());
        CreateMap<QuizAttempt, QuizAttemptDto>()
            .ForMember(dest => dest.QuizTitle, opt => opt.MapFrom(src => src.Quiz.Title));

        // Trading mappings
        CreateMap<VirtualTradingPortfolio, PortfolioDto>()
            .ForMember(dest => dest.PortfolioValue, opt => opt.MapFrom(src =>
                src.CurrentBalance + src.Holdings.Sum(h => h.CurrentValue)));
        CreateMap<PortfolioHolding, HoldingDto>();
        CreateMap<VirtualTrade, TradeDto>();

        // Live class mappings
        CreateMap<LiveClass, LiveClassDto>()
            .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : null))
            .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor.FullName));
        CreateMap<CreateLiveClassRequest, LiveClass>();

        // Forum mappings
        CreateMap<ForumTopic, ForumTopicDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
            .ForMember(dest => dest.UserProfileImage, opt => opt.MapFrom(src => src.User.ProfileImageUrl))
            .ForMember(dest => dest.ReplyCount, opt => opt.MapFrom(src => src.Replies.Count))
            .ForMember(dest => dest.LastReplyAt, opt => opt.MapFrom(src =>
                src.Replies.Any() ? src.Replies.Max(r => r.CreatedAt) : (DateTime?)null));

        CreateMap<ForumTopic, ForumTopicDetailDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
            .ForMember(dest => dest.UserProfileImage, opt => opt.MapFrom(src => src.User.ProfileImageUrl))
            .ForMember(dest => dest.ReplyCount, opt => opt.MapFrom(src => src.Replies.Count));

        CreateMap<ForumReply, ForumReplyDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
            .ForMember(dest => dest.UserProfileImage, opt => opt.MapFrom(src => src.User.ProfileImageUrl))
            .ForMember(dest => dest.HasUpvoted, opt => opt.Ignore());

        CreateMap<CreateTopicRequest, ForumTopic>();
        CreateMap<CreateReplyRequest, ForumReply>();

        // Certificate mappings
        CreateMap<Certificate, CertificateDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
            .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course.Title));
    }
}
