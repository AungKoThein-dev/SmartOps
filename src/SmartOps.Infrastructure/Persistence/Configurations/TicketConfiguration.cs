using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartOps.Core.Entities;

namespace SmartOps.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(4000);

        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(t => t.Priority).IsRequired().HasMaxLength(20);
        builder.Property(t => t.Category).IsRequired().HasMaxLength(50);

        builder.Property(t => t.FailureReason)
            .HasMaxLength(1000);

        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.CreatedAtUtc);
    }
}