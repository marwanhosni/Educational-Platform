using Educational_Platform.Core.Common;
using Educational_Platform.Core.Dtos.PaymentGateway;

namespace Educational_Platform.Core.Interface;

public interface IPaymentGatewayService
{
    Task<ApiResponse<CheckoutResponseDto>> InitiateCheckoutAsync(CheckoutRequestDto dto, string studentUserId);

    Task<ApiResponse<object>> ProcessPaymobWebhookAsync(PaymobWebhookPayload payload, string? hmacHeader);

    Task<ApiResponse<object>> SimulatePaymentSuccessAsync(SimulatePaymentWebhookDto dto);
}