using TwoWheelerTaxi.Application.DTOs.Payment;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Domain.Entities;
using TwoWheelerTaxi.Domain.Enums;

namespace TwoWheelerTaxi.Application.Services;

/// <summary>
/// Mock payment service for Phase 1. All payments auto-succeed.
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<PaymentResponse?> GetPaymentByBookingIdAsync(Guid bookingId)
    {
        var payment = await _paymentRepository.GetByBookingIdAsync(bookingId);
        return payment == null ? null : MapToResponse(payment);
    }

    public async Task<PaymentResponse> ProcessPaymentAsync(Guid bookingId, decimal amount)
    {
        // Check if payment already exists
        var existingPayment = await _paymentRepository.GetByBookingIdAsync(bookingId);

        if (existingPayment != null)
        {
            return MapToResponse(existingPayment);
        }

        // Create mock payment - auto success
        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            BookingId = bookingId,
            Amount = amount,
            PaymentMethod = PaymentMethod.Cash, // Default to cash for Phase 1
            Status = PaymentStatus.Success,     // Mock: always succeeds
            TransactionId = $"MOCK-{Guid.NewGuid():N}"[..20],
            ProcessedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        await _paymentRepository.AddAsync(payment);

        return MapToResponse(payment);
    }

    private static PaymentResponse MapToResponse(Payment payment)
    {
        return new PaymentResponse
        {
            Id = payment.Id,
            BookingId = payment.BookingId,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod.ToString(),
            Status = payment.Status.ToString(),
            TransactionId = payment.TransactionId,
            ProcessedAt = payment.ProcessedAt
        };
    }
}
