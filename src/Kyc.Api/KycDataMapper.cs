using System.Globalization;

namespace Kyc.Api;

public static class KycDataMapper
{
    public static AggregatedKycData Map(string ssn, PersonalDetails personal,
        ContactDetails? contact, KycForm? form)
    {
        string? Value(string key) => form?.Items?.FirstOrDefault(i => i.Key == key)?.Value;
        var email = contact?.Emails?.OrderByDescending(e => e.Preferred).FirstOrDefault();
        var phone = contact?.PhoneNumbers?.OrderByDescending(p => p.Preferred).FirstOrDefault();
        var taxCountry = Value("tax_country");
        int? income = int.TryParse(Value("annual_income"), NumberStyles.Integer,
            CultureInfo.InvariantCulture, out var amount) ? amount : null;
        return new(ssn, personal.FirstName, personal.SurName, personal.Address,
            phone?.Number, email?.EmailAddress,
            string.IsNullOrWhiteSpace(taxCountry) ? null : taxCountry, income);
    }
}
