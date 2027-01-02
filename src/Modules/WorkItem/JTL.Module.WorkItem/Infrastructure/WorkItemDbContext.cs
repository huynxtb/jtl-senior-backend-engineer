using JTL.Module.WorkItem.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using WorkItemEntity = JTL.Module.WorkItem.Domain.WorkItem;

namespace JTL.Module.WorkItem.Infrastructure;

internal class WorkItemDbContext(DbContextOptions<WorkItemDbContext> dbContextOptions)
    : DbContext(dbContextOptions)
{
    public DbSet<WorkItemEntity> WorkItems => Set<WorkItemEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var assigneeIdConverter = new ValueConverter<AssigneeId, Guid>(
            assigneeId => assigneeId.Value,
            value => AssigneeId.Create(value));

        modelBuilder.Entity<WorkItemEntity>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Id).ValueGeneratedNever();
            entity.Property(item => item.AssigneeId)
                .HasConversion(assigneeIdConverter)
                .IsRequired();
            entity.Property(item => item.Name).IsRequired();
        });
    }
}
