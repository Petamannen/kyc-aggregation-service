using Microsoft.EntityFrameworkCore;

namespace Kyc.Api;

public class KycDbContext(DbContextOptions<KycDbContext> options) : DbContext(options)
{
    public DbSet<AggregatedKycData> Customers => Set<AggregatedKycData>();
    protected override void OnModelCreating(ModelBuilder builder) =>
        builder.Entity<AggregatedKycData>().HasKey(c => c.Ssn);
}
