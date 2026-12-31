using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartOps.Application.Tickets.Commands.AssignTicket;
using SmartOps.Application.Tickets.Commands.CloseTicket;
using SmartOps.Application.Tickets.Commands.CreateTicket;
using SmartOps.Application.Tickets.Commands.FailTicket;
using SmartOps.Application.Tickets.Commands.ResolveTicket;
using SmartOps.Application.Tickets.Commands.RetryTicket;
using SmartOps.Application.Tickets.Commands.StartWork;
using SmartOps.Application.Tickets.Queries.GetTicketById;
using SmartOps.Application.Tickets.Queries.GetTickets;
using SmartOps.Core.Exceptions;
using SmartOps.Ticket.Api.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace SmartOps.Ticket.Api.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ISender _sender;

    public TicketsController(ISender sender) => _sender = sender;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request, CancellationToken ct)
    {
        var command = new CreateTicketCommand(request.Title, request.Description, request.Priority ?? "Medium", request.Category ?? "Operations");
        var result = await _sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetTicketByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{id:guid}/assign")]
    public async Task<IActionResult> Assign(Guid id, [FromBody] AssignTicketRequest request, CancellationToken ct)
    {
        try
        {
            var result = await _sender.Send(new AssignTicketCommand(id, request.TechnicianId), ct);
            return Ok(result);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/start")]
    public async Task<IActionResult> Start(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _sender.Send(new StartWorkCommand(id), ct);
            return Ok(result);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/resolve")]
    public async Task<IActionResult> Resolve(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _sender.Send(new ResolveTicketCommand(id), ct);
            return Ok(result);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/close")]
    public async Task<IActionResult> Close(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _sender.Send(new CloseTicketCommand(id), ct);
            return Ok(result);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/fail")]
    public async Task<IActionResult> Fail(Guid id, [FromBody] FailTicketRequest request, CancellationToken ct)
    {
        try
        {
            var result = await _sender.Send(new FailTicketCommand(id, request.Reason), ct);
            return Ok(result);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/retry")]
    public async Task<IActionResult> Retry(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _sender.Send(new RetryTicketCommand(id), ct);
            return Ok(result);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    => Ok(await _sender.Send(new GetTicketsQuery(), ct));
}