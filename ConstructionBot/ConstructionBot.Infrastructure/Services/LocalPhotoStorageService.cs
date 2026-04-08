using ConstructionBot.Domain.Interfaces;

namespace ConstructionBot.Infrastructure.Services;

public class LocalPhotoStorageService : IPhotoStorageService
{
    // Mock implementation for demonstration. In production, this would upload to S3/Azure Blob.
    public Task<string> SavePhotoAsync(Stream photoStream, string fileName)
    {
        return Task.FromResult($"/photos/{Guid.NewGuid()}_{fileName}");
    }

    public Task DeletePhotoAsync(string url)
    {
        return Task.CompletedTask;
    }
}
