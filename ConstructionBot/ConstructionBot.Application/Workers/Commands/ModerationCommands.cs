using ConstructionBot.Domain.Interfaces;
using MediatR;

namespace ConstructionBot.Application.Workers.Commands;

public record ApproveWorkerCommand(Guid Id) : IRequest<bool>;

public class ApproveWorkerCommandHandler : IRequestHandler<ApproveWorkerCommand, bool>
{
    private readonly IWorkerRepository _workerRepository;

    public ApproveWorkerCommandHandler(IWorkerRepository workerRepository)
    {
        _workerRepository = workerRepository;
    }

    public async Task<bool> Handle(ApproveWorkerCommand request, CancellationToken cancellationToken)
    {
        var worker = await _workerRepository.GetByIdAsync(request.Id);
        if (worker == null) return false;

        worker.IsApproved = true;
        await _workerRepository.UpdateAsync(worker);
        return true;
    }
}

public record RejectWorkerCommand(Guid Id) : IRequest<bool>;

public class RejectWorkerCommandHandler : IRequestHandler<RejectWorkerCommand, bool>
{
    private readonly IWorkerRepository _workerRepository;

    public RejectWorkerCommandHandler(IWorkerRepository workerRepository)
    {
        _workerRepository = workerRepository;
    }

    public async Task<bool> Handle(RejectWorkerCommand request, CancellationToken cancellationToken)
    {
        var worker = await _workerRepository.GetByIdAsync(request.Id);
        if (worker == null) return false;

        await _workerRepository.DeleteAsync(request.Id);
        return true;
    }
}
