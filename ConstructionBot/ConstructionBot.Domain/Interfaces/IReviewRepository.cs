using ConstructionBot.Domain.Entities;

namespace ConstructionBot.Domain.Interfaces;

public interface IReviewRepository
{
    Task AddAsync(Review review);
    Task<IEnumerable<Review>> GetByWorkerIdAsync(Guid workerId);
}
