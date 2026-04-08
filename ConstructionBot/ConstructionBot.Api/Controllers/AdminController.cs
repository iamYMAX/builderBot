using ConstructionBot.Application.Workers.Commands;
using ConstructionBot.Application.Workers.Queries;
using ConstructionBot.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConstructionBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IWorkerRepository _workerRepository;

    public AdminController(IMediator mediator, IWorkerRepository workerRepository)
    {
        _mediator = mediator;
        _workerRepository = workerRepository;
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        var workers = await _workerRepository.GetPendingWorkersAsync();
        return Ok(workers);
    }

    [HttpGet("workers")]
    public async Task<IActionResult> GetAllWorkers()
    {
        var workers = await _mediator.Send(new SearchWorkersQuery(null));
        return Ok(workers);
    }

    [HttpPost("approve/{id}")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var result = await _mediator.Send(new ApproveWorkerCommand(id));
        if (!result) return NotFound();
        return Ok();
    }

    [HttpPost("reject/{id}")]
    public async Task<IActionResult> Reject(Guid id)
    {
        var result = await _mediator.Send(new RejectWorkerCommand(id));
        if (!result) return NotFound();
        return Ok();
    }

    [HttpDelete("worker/{id}")]
    public async Task<IActionResult> DeleteWorker(Guid id)
    {
        var result = await _mediator.Send(new RejectWorkerCommand(id));
        if (!result) return NotFound();
        return Ok();
    }
}
