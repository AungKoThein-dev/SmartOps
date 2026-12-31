using SmartOps.Core.Entities;
using SmartOps.Core.Enums;
using SmartOps.Core.Exceptions;
using Xunit;

namespace SmartOps.Core.Tests;

public class TicketStateMachineTests
{
    [Fact]
    public void NewTicket_StartsInNewStatus()
    {
        var ticket = Ticket.Create("Printer broken", "3rd floor printer not working");
        Assert.Equal(TicketStatus.New, ticket.Status);
    }

    [Fact]
    public void AssignTo_FromNew_ChangesStatusToAssigned()
    {
        var ticket = Ticket.Create("Printer broken", "desc");
        var techId = Guid.NewGuid();
        ticket.AssignTo(techId);
        Assert.Equal(TicketStatus.Assigned, ticket.Status);
        Assert.Equal(techId, ticket.AssignedTechnicianId);
    }

    [Fact]
    public void CannotStartWork_FromNew_Throws()
    {
        var ticket = Ticket.Create("Printer broken", "desc");
        Assert.Throws<DomainException>(() => ticket.StartWork());
    }

    [Fact]
    public void FullLifecycle_New_Assigned_InProgress_Resolved_Closed()
    {
        var ticket = Ticket.Create("Printer broken", "desc");
        ticket.AssignTo(Guid.NewGuid());
        ticket.StartWork();
        ticket.Resolve();
        ticket.Close();
        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }

    [Fact]
    public void Failed_Retry_ReturnsToAssignedIfTechnicianExists()
    {
        var ticket = Ticket.Create("Printer broken", "desc");
        var techId = Guid.NewGuid();
        ticket.AssignTo(techId);
        ticket.Fail("Network timeout");
        ticket.Retry();
        Assert.Equal(TicketStatus.Assigned, ticket.Status);
        Assert.Null(ticket.FailureReason);
        Assert.Equal(techId, ticket.AssignedTechnicianId);
    }

    [Fact]
    public void Failed_Retry_ReturnsToNewIfNoTechnician()
    {
        var ticket = Ticket.Create("Printer broken", "desc");
        ticket.Fail("Queue error");
        ticket.Retry();
        Assert.Equal(TicketStatus.New, ticket.Status);
    }
}