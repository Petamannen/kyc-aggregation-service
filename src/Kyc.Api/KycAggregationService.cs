using Microsoft.EntityFrameworkCore;

namespace Kyc.Api;

public class KycAggregationService(KycDbContext db, CustomerDataClient client)
{
    public async Task<AggregatedKycData?> GetAsync(string ssn, CancellationToken ct)
    {
        var stored = await db.Customers.FindAsync(new object[] { ssn }, ct);
        if (stored is not null) return stored;

        var personal = await client.GetAsync<PersonalDetails>("personal-details", ssn, ct);
        if (personal is null) return null;
        var contact = await client.GetAsync<ContactDetails>("contact-details", ssn, ct);
        var form = await client.GetAsync<KycForm>("kyc-form", ssn, ct);
        var customer = KycDataMapper.Map(ssn, personal, contact, form);
        db.Customers.Add(customer);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException)
        {
            // Another request may have inserted the same customer concurrently.
            db.ChangeTracker.Clear();
            var existing = await db.Customers.AsNoTracking().SingleOrDefaultAsync(c => c.Ssn == ssn, ct);
            if (existing is not null) return existing;
            throw;
        }
        return customer;
    }
}
