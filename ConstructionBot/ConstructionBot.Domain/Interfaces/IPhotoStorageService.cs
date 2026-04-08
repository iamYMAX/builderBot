namespace ConstructionBot.Domain.Interfaces;

public interface IPhotoStorageService
{
    Task<string> SavePhotoAsync(Stream photoStream, string fileName);
    Task DeletePhotoAsync(string url);
}
