using BookingManagement.Application.DTOs;
using BookingManagement.Application.Queries.GetAuditLogById;
using BookingManagement.Application.Queries.GetAuditLogs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookingManagement.Api.Controllers;

[ApiController]
[Route("api/audit")]
public class AuditController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuditController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<AuditLogDto>>> Get(
        [FromQuery] GetAuditLogsQuery query, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(query, cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AuditLogDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var log = await _mediator.Send(new GetAuditLogByIdQuery(id), cancellationToken);
        return Ok(log);
    }
}
