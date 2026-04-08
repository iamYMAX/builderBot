using ConstructionBot.Application.Workers.Queries;
using ConstructionBot.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConstructionBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkersController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] ServiceType? serviceType)
    {
        var workers = await _mediator.Send(new SearchWorkersQuery(serviceType));
        return Ok(workers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var worker = await _mediator.Send(new GetWorkerByIdQuery(id));
        if (worker == null) return NotFound();
        return Ok(worker);
    }
}
