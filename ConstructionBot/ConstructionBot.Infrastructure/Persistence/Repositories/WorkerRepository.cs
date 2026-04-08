using ConstructionBot.Domain.Entities;
using ConstructionBot.Domain.Enums;
using ConstructionBot.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConstructionBot.Infrastructure.Persistence.Repositories;

public class WorkerRepository : IWorkerRepository
{
    private readonly ApplicationDbContext _context;

    public WorkerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Worker?> GetByIdAsync(Guid id)
    {
        return await _context.Workers
            .Include(w => w.Photos)
            .Include(w => w.Reviews)
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<Worker?> GetByTelegramIdAsync(long telegramId)
    {
        return await _context.Workers
            .Include(w => w.Photos)
            .FirstOrDefaultAsync(w => w.TelegramId == telegramId);
    }

    public async Task<IEnumerable<Worker>> SearchAsync(ServiceType? serviceType)
    {
        var query = _context.Workers
            .Include(w => w.Photos)
            .Where(w => w.IsApproved);

        if (serviceType.HasValue)
        {
            query = query.Where(w => w.ServiceType == serviceType.Value);
        }

        return await query.OrderByDescending(w => w.AverageRating).ToListAsync();
    }

    public async Task<IEnumerable<Worker>> GetPendingWorkersAsync()
    {
        return await _context.Workers
            .Include(w => w.Photos)
            .Where(w => w.IsApproved == false)
            .ToListAsync();
    }

    public async Task AddAsync(Worker worker)
    {
        await _context.Workers.AddAsync(worker);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Worker worker)
    {
        _context.Workers.Update(worker);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var worker = await _context.Workers.FindAsync(id);
        if (worker != null)
        {
            _context.Workers.Remove(worker);
            await _context.SaveChangesAsync();
        }
    }
}
