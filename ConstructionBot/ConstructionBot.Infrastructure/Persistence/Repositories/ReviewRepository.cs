using ConstructionBot.Domain.Entities;
using ConstructionBot.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConstructionBot.Infrastructure.Persistence.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly ApplicationDbContext _context;

    public ReviewRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Review review)
    {
        await _context.Reviews.AddAsync(review);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Review>> GetByWorkerIdAsync(Guid workerId)
    {
        return await _context.Reviews
            .Where(r => r.WorkerId == workerId)
            .ToListAsync();
    }
}
