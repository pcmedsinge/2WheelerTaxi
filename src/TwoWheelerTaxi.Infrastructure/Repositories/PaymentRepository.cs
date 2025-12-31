using Microsoft.EntityFrameworkCore;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Domain.Entities;
using TwoWheelerTaxi.Infrastructure.Data;

namespace TwoWheelerTaxi.Infrastructure.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _context;

    public PaymentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Payment> AddAsync(Payment payment)
    {
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task<Payment?> GetByBookingIdAsync(Guid bookingId)
    {
        return await _context.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.BookingId == bookingId);
    }
}
