using MediatR;
using SmartOps.Application.Tickets.Dtos;
using SmartOps.Core.Interfaces;

namespace SmartOps.Application.Tickets.Queries.GetTicketById;

public class GetTicketByIdHandler : IRequestHandler<GetTicketByIdQuery, TicketDto?>
{
    private readonly ITicketRepository _repository;

    public GetTicketByIdHandler(ITicketRepository repository) => _repository = repository;

    public async Task<TicketDto?> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var ticket = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return ticket is null ? null : TicketDto.FromEntity(ticket);
    }
}