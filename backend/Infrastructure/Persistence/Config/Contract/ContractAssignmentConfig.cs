using backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infrastructure.Persistence.Config;

public class ContractAssignmentConfig : IEntityTypeConfiguration<ContractAssignment>
{
  public void Configure(EntityTypeBuilder<ContractAssignment> builder)
  {
    builder.ToTable("contract_assignments", DbSchemas.Contracts);
    builder.HasKey(x => x.Id);

    builder.Property(x => x.Id)
      .HasColumnName("id")
      .IsRequired();

    builder.Property(x => x.ContractId)
      .HasColumnName("contract_id")
      .IsRequired();

    builder.Property(x => x.PentesterId)
      .HasColumnName("pentester_id")
      .IsRequired();

    builder.Property(x => x.AssignedAt)
      .HasColumnName("assigned_at")
      .IsRequired();

    builder.Property(x => x.IsActive)
      .HasColumnName("is_active")
      .IsRequired();
    
    builder.Property(x => x.DeactivatedAt)
      .HasColumnName("deactivated_at");

    builder.HasIndex(x => new { x.ContractId, x.PentesterId })
      .HasFilter("is_active = true")
      .IsUnique();

    builder
      .HasOne(x => x.PentesterProfile)
      .WithMany()
      .HasForeignKey(x => x.PentesterId)
      .OnDelete(DeleteBehavior.NoAction);
  }
}