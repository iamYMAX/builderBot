using ConstructionBot.Domain.Entities;
using ConstructionBot.Domain.Enums;
using ConstructionBot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ConstructionBot.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task Initialize(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Workers.AnyAsync())
        {
            return;
        }

        var worker1 = new Worker
        {
            Id = Guid.NewGuid(),
            TelegramId = 123456789,
            FullName = "John Doe",
            Phone = "+1234567890",
            ServiceType = ServiceType.Finishing,
            Description = "Expert in interior finishing with 10 years experience.",
            IsApproved = true,
            AverageRating = 4.5,
            Photos = new List<Photo> { new Photo { Url = "https://example.com/photo1.jpg" } },
            CreatedAt = DateTime.UtcNow
        };

        var worker2 = new Worker
        {
            Id = Guid.NewGuid(),
            TelegramId = 987654321,
            FullName = "Jane Smith",
            Phone = "+9876543210",
            ServiceType = ServiceType.Roofing,
            Description = "Reliable roofing services for all types of buildings.",
            IsApproved = true,
            AverageRating = 5.0,
            Photos = new List<Photo> { new Photo { Url = "https://example.com/photo2.jpg" } },
            CreatedAt = DateTime.UtcNow
        };

        await context.Workers.AddRangeAsync(worker1, worker2);

        var review1 = new Review
        {
            Id = Guid.NewGuid(),
            WorkerId = worker1.Id,
            Rating = 4,
            Comment = "Good work, but slightly delayed.",
            CreatedAt = DateTime.UtcNow
        };

        var review2 = new Review
        {
            Id = Guid.NewGuid(),
            WorkerId = worker1.Id,
            Rating = 5,
            Comment = "Excellent finishing!",
            CreatedAt = DateTime.UtcNow
        };

        await context.Reviews.AddRangeAsync(review1, review2);
        await context.SaveChangesAsync();
    }
}
