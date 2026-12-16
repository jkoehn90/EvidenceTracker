// Data/EvidenceDbContext.cs
using EvidenceTracker.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace EvidenceTracker.Data;

public class EvidenceDbContext : DbContext
{
    public EvidenceDbContext(DbContextOptions<EvidenceDbContext> options) : base(options) { }

    public DbSet<Case> Cases => Set<Case>();
    public DbSet<EvidenceItem> EvidenceItems => Set<EvidenceItem>();
    public DbSet<CustodyEvent> CustodyEvents => Set<CustodyEvent>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Capture pending changes before saving (the state resets afterward)
        var pending = ChangeTracker.Entries()
            .Where(e => e.Entity is not AuditLog &&
                        e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(e => new
            {
                Entry = e,
                Action = e.State.ToString(),
                Details = e.State == EntityState.Modified
                    ? "Changed: " + string.Join(", ", e.Properties.Where(p => p.IsModified).Select(p => p.Metadata.Name))
                    : null,
                Key = e.State == EntityState.Added ? null : GetKey(e)
            })
            .ToList();

        var result = await base.SaveChangesAsync(cancellationToken);

        if (pending.Count > 0)
        {
            foreach (var p in pending)
            {
                AuditLogs.Add(new AuditLog
                {
                    EntityName = p.Entry.Entity.GetType().Name,
                    EntityId = p.Key ?? GetKey(p.Entry), // new rows get their ID only after the save
                    Action = p.Action,
                    Details = p.Details
                });
            }
            await base.SaveChangesAsync(cancellationToken);
        }

        return result;
    }

    private static string GetKey(EntityEntry entry) =>
        string.Join(",", entry.Metadata.FindPrimaryKey()!.Properties
            .Select(p => entry.Property(p.Name).CurrentValue));
}