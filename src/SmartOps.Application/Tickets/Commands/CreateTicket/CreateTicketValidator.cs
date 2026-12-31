using SmartOps.Core.Exceptions;

namespace SmartOps.Application.Tickets.Commands.CreateTicket;

public static class CreateTicketValidator
{
    public static void Validate(CreateTicketCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Title))
            throw new DomainException("Title is required.");
    }
}