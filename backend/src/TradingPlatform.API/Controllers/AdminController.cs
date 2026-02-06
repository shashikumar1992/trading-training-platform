using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Application.DTOs.Auth;
using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Domain.Entities;
using TradingPlatform.Domain.Interfaces;

namespace TradingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class AdminController : ControllerBase
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Course> _courseRepository;
    private readonly IRepository<Payment> _paymentRepository;
    private readonly IRepository<Enrollment> _enrollmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        IRepository<User> userRepository,
        IRepository<Course> courseRepository,
        IRepository<Payment> paymentRepository,
        IRepository<Enrollment> enrollmentRepository,
        IUnitOfWork unitOfWork,
        ILogger<AdminController> logger)
    {
        _userRepository = userRepository;
        _courseRepository = courseRepository;
        _paymentRepository = paymentRepository;
        _enrollmentRepository = enrollmentRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var users = await _userRepository.GetAllAsync();
        var pagedUsers = users
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Email = u.Email,
                FullName = u.FullName,
                Phone = u.Phone,
                Role = u.Role,
                SubscriptionTier = u.SubscriptionTier,
                SubscriptionExpiry = u.SubscriptionExpiry,
                IsActive = u.IsActive,
                EmailVerified = u.EmailVerified,
                CreatedAt = u.CreatedAt
            })
            .ToList();

        var response = new PagedResponse<UserDto>
        {
            Items = pagedUsers,
            TotalCount = users.Count(),
            PageNumber = page,
            PageSize = pageSize
        };

        return Ok(ApiResponse<PagedResponse<UserDto>>.SuccessResponse(response));
    }

    [HttpPut("users/{userId}/status")]
    public async Task<IActionResult> UpdateUserStatus(int userId, [FromBody] UpdateUserStatusRequest request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return NotFound(ApiResponse<bool>.FailureResponse("User not found"));

        user.IsActive = request.IsActive;
        await _userRepository.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return Ok(ApiResponse<bool>.SuccessResponse(true, $"User {(request.IsActive ? "activated" : "deactivated")}"));
    }

    [HttpPut("users/{userId}/role")]
    public async Task<IActionResult> UpdateUserRole(int userId, [FromBody] UpdateUserRoleRequest request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return NotFound(ApiResponse<bool>.FailureResponse("User not found"));

        user.Role = request.Role;
        await _userRepository.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return Ok(ApiResponse<bool>.SuccessResponse(true, "User role updated"));
    }

    [HttpGet("analytics")]
    public async Task<IActionResult> GetAnalytics()
    {
        var users = await _userRepository.GetAllAsync();
        var courses = await _courseRepository.GetAllAsync();
        var payments = await _paymentRepository.GetAllAsync();
        var enrollments = await _enrollmentRepository.GetAllAsync();

        var analytics = new AnalyticsDto
        {
            TotalUsers = users.Count(),
            TotalCourses = courses.Count(),
            TotalEnrollments = enrollments.Count(),
            TotalRevenue = payments.Where(p => p.Status == Domain.Enums.PaymentStatus.Success).Sum(p => p.Amount),
            NewUsersThisMonth = users.Count(u => u.CreatedAt >= DateTime.UtcNow.AddDays(-30)),
            NewEnrollmentsThisMonth = enrollments.Count(e => e.EnrolledDate >= DateTime.UtcNow.AddDays(-30)),
            RevenueThisMonth = payments
                .Where(p => p.Status == Domain.Enums.PaymentStatus.Success && p.PaymentDate >= DateTime.UtcNow.AddDays(-30))
                .Sum(p => p.Amount),
            ActiveSubscriptions = users.Count(u => u.SubscriptionExpiry > DateTime.UtcNow)
        };

        return Ok(ApiResponse<AnalyticsDto>.SuccessResponse(analytics));
    }

    [HttpGet("payments")]
    public async Task<IActionResult> GetPayments([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var payments = await _paymentRepository.GetAllAsync();
        var pagedPayments = payments
            .OrderByDescending(p => p.PaymentDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var response = new PagedResponse<Payment>
        {
            Items = pagedPayments,
            TotalCount = payments.Count(),
            PageNumber = page,
            PageSize = pageSize
        };

        return Ok(ApiResponse<PagedResponse<Payment>>.SuccessResponse(response));
    }
}

public class UpdateUserStatusRequest
{
    public bool IsActive { get; set; }
}

public class UpdateUserRoleRequest
{
    public Domain.Enums.UserRole Role { get; set; }
}

public class AnalyticsDto
{
    public int TotalUsers { get; set; }
    public int TotalCourses { get; set; }
    public int TotalEnrollments { get; set; }
    public decimal TotalRevenue { get; set; }
    public int NewUsersThisMonth { get; set; }
    public int NewEnrollmentsThisMonth { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public int ActiveSubscriptions { get; set; }
}
