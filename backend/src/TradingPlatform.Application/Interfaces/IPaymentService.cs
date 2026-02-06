using TradingPlatform.Application.DTOs.Payment;

namespace TradingPlatform.Application.Interfaces;

public interface IPaymentService
{
    Task<CreateOrderResponse> CreateOrderAsync(int userId, CreateOrderRequest request);
    Task<PaymentDto> VerifyPaymentAsync(int userId, VerifyPaymentRequest request);
    Task<List<PaymentDto>> GetPaymentHistoryAsync(int userId);
    Task<CouponValidationResponse> ValidateCouponAsync(CouponValidationRequest request);
    Task<List<SubscriptionPlanDto>> GetSubscriptionPlansAsync();
    Task<PaymentDto> CreateSubscriptionAsync(int userId, CreateSubscriptionRequest request);
}
