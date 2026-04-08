using ConstructionBot.Domain.Entities;
using ConstructionBot.Domain.Enums;

namespace ConstructionBot.Domain.Interfaces;

public interface IWorkerRepository
{
    Task<Worker?> GetByIdAsync(Guid id);
    Task<Worker?> GetByTelegramIdAsync(long telegramId);
    Task<IEnumerable<Worker>> SearchAsync(ServiceType? serviceType);
    Task<IEnumerable<Worker>> GetPendingWorkersAsync();
    Task AddAsync(Worker worker);
    Task UpdateAsync(Worker worker);
    Task DeleteAsync(Guid id);
}
