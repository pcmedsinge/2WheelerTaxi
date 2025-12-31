using Microsoft.EntityFrameworkCore;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Domain.Entities;
using TwoWheelerTaxi.Domain.Enums;
using TwoWheelerTaxi.Infrastructure.Data;

namespace TwoWheelerTaxi.Infrastructure.Repositories;

public class RiderRepository : IRiderRepository
{
    private readonly AppDbContext _context;

    public RiderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Rider> AddAsync(Rider rider)
    {
        _context.Riders.Add(rider);
        await _context.SaveChangesAsync();
        return rider;
    }

    public async Task<Rider?> GetByIdAsync(Guid id)
    {
        return await _context.Riders
            .FirstOrDefaultAsync(r => r.Id == id && r.IsActive);
    }

    public async Task<Rider?> GetFirstApprovedRiderAsync()
    {
        return await _context.Riders
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.ApprovalStatus == ApprovalStatus.Approved && r.IsActive);
    }

    public async Task<List<Rider>> GetByApprovalStatusAsync(ApprovalStatus status)
    {
        return await _context.Riders
            .AsNoTracking()
            .Where(r => r.ApprovalStatus == status && r.IsActive)
            .ToListAsync();
    }

    public async Task UpdateAsync(Rider rider)
    {
        _context.Riders.Update(rider);
        await _context.SaveChangesAsync();
    }
}
