using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartOps.Core.Entities;

namespace SmartOps.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.EventName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Payload)
            .IsRequired()
            .HasMaxLength(4000);

        builder.HasIndex(a => a.TicketId);
        builder.HasIndex(a => a.OccurredAtUtc);
    }
}