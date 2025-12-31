using Microsoft.EntityFrameworkCore;
using TwoWheelerTaxi.Application.Interfaces;
using TwoWheelerTaxi.Domain.Entities;
using TwoWheelerTaxi.Infrastructure.Data;

namespace TwoWheelerTaxi.Infrastructure.Repositories;

public class CommuterRepository : ICommuterRepository
{
    private readonly AppDbContext _context;

    public CommuterRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Commuter> AddAsync(Commuter commuter)
    {
        _context.Commuters.Add(commuter);
        await _context.SaveChangesAsync();
        return commuter;
    }

    public async Task<Commuter?> GetByIdAsync(Guid id)
    {
        return await _context.Commuters
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
    }
}
