// Data/EvidenceDbContext.cs
using EvidenceTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace EvidenceTracker.Data;

public class EvidenceDbContext : DbContext
{
    public EvidenceDbContext(DbContextOptions<EvidenceDbContext> options) : base(options) { }

    public DbSet<Case> Cases => Set<Case>();
    public DbSet<EvidenceItem> EvidenceItems => Set<EvidenceItem>();
    public DbSet<CustodyEvent> CustodyEvents => Set<CustodyEvent>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
}