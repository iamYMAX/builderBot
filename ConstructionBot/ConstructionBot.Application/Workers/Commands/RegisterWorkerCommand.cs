using ConstructionBot.Domain.Entities;
using ConstructionBot.Domain.Interfaces;
using MediatR;

namespace ConstructionBot.Application.Workers.Commands;

public record RegisterWorkerCommand(
    long TelegramId,
    string FullName,
    string Phone,
    int ServiceType,
    string Description,
    List<Stream> PhotoStreams) : IRequest<Guid>;

public class RegisterWorkerCommandHandler : IRequestHandler<RegisterWorkerCommand, Guid>
{
    private readonly IWorkerRepository _workerRepository;
    private readonly IPhotoStorageService _photoStorageService;

    public RegisterWorkerCommandHandler(IWorkerRepository workerRepository, IPhotoStorageService photoStorageService)
    {
        _workerRepository = workerRepository;
        _photoStorageService = photoStorageService;
    }

    public async Task<Guid> Handle(RegisterWorkerCommand request, CancellationToken cancellationToken)
    {
        var existing = await _workerRepository.GetByTelegramIdAsync(request.TelegramId);
        if (existing != null)
        {
            throw new InvalidOperationException("Worker already registered");
        }

        var photoUrls = new List<string>();
        foreach (var stream in request.PhotoStreams)
        {
            var url = await _photoStorageService.SavePhotoAsync(stream, "photo.jpg");
            photoUrls.Add(url);
        }

        var worker = new Worker
        {
            Id = Guid.NewGuid(),
            TelegramId = request.TelegramId,
            FullName = request.FullName,
            Phone = request.Phone,
            ServiceType = (Domain.Enums.ServiceType)request.ServiceType,
            Description = request.Description,
            IsApproved = false,
            Photos = photoUrls.Select(url => new Photo { Url = url }).ToList()
        };

        await _workerRepository.AddAsync(worker);
        return worker.Id;
    }
}
