using TwoWheelerTaxi.Domain.Entities;
using TwoWheelerTaxi.Domain.Enums;

namespace TwoWheelerTaxi.Application.Interfaces;

public interface IRiderRepository
{
    Task<Rider> AddAsync(Rider rider);
    Task<Rider?> GetByIdAsync(Guid id);
    Task<Rider?> GetFirstApprovedRiderAsync();
    Task<List<Rider>> GetByApprovalStatusAsync(ApprovalStatus status);
    Task UpdateAsync(Rider rider);
}
