using ConstructionBot.Domain.Entities;
using ConstructionBot.Domain.Interfaces;
using MediatR;

namespace ConstructionBot.Application.Reviews.Commands;

public record AddReviewCommand(Guid WorkerId, int Rating, string Comment) : IRequest<bool>;

public class AddReviewCommandHandler : IRequestHandler<AddReviewCommand, bool>
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IWorkerRepository _workerRepository;

    public AddReviewCommandHandler(IReviewRepository reviewRepository, IWorkerRepository workerRepository)
    {
        _reviewRepository = reviewRepository;
        _workerRepository = workerRepository;
    }

    public async Task<bool> Handle(AddReviewCommand request, CancellationToken cancellationToken)
    {
        var worker = await _workerRepository.GetByIdAsync(request.WorkerId);
        if (worker == null) return false;

        var review = new Review
        {
            Id = Guid.NewGuid(),
            WorkerId = request.WorkerId,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(review);

        // Recalculate average rating
        var reviews = await _reviewRepository.GetByWorkerIdAsync(request.WorkerId);
        worker.AverageRating = reviews.Average(r => r.Rating);
        await _workerRepository.UpdateAsync(worker);

        return true;
    }
}
