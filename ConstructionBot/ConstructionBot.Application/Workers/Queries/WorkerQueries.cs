using ConstructionBot.Application.DTOs;
using ConstructionBot.Domain.Enums;
using ConstructionBot.Domain.Interfaces;
using MediatR;

namespace ConstructionBot.Application.Workers.Queries;

public record SearchWorkersQuery(ServiceType? ServiceType) : IRequest<IEnumerable<WorkerDto>>;

public class SearchWorkersQueryHandler : IRequestHandler<SearchWorkersQuery, IEnumerable<WorkerDto>>
{
    private readonly IWorkerRepository _workerRepository;

    public SearchWorkersQueryHandler(IWorkerRepository workerRepository)
    {
        _workerRepository = workerRepository;
    }

    public async Task<IEnumerable<WorkerDto>> Handle(SearchWorkersQuery request, CancellationToken cancellationToken)
    {
        var workers = await _workerRepository.SearchAsync(request.ServiceType);
        return workers.Select(w => new WorkerDto
        {
            Id = w.Id,
            FullName = w.FullName,
            Phone = w.Phone,
            ServiceType = w.ServiceType,
            Description = w.Description,
            AverageRating = w.AverageRating,
            PhotoUrls = w.Photos.Select(p => p.Url).ToList()
        });
    }
}

public record GetWorkerByIdQuery(Guid Id) : IRequest<WorkerDto?>;

public class GetWorkerByIdQueryHandler : IRequestHandler<GetWorkerByIdQuery, WorkerDto?>
{
    private readonly IWorkerRepository _workerRepository;

    public GetWorkerByIdQueryHandler(IWorkerRepository workerRepository)
    {
        _workerRepository = workerRepository;
    }

    public async Task<WorkerDto?> Handle(GetWorkerByIdQuery request, CancellationToken cancellationToken)
    {
        var w = await _workerRepository.GetByIdAsync(request.Id);
        if (w == null) return null;

        return new WorkerDto
        {
            Id = w.Id,
            FullName = w.FullName,
            Phone = w.Phone,
            ServiceType = w.ServiceType,
            Description = w.Description,
            AverageRating = w.AverageRating,
            PhotoUrls = w.Photos.Select(p => p.Url).ToList()
        };
    }
}
