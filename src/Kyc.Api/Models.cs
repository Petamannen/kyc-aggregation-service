namespace Kyc.Api;

public record PersonalDetails(string FirstName, string SurName, string Address);
public record Email(bool Preferred, string EmailAddress);
public record PhoneNumber(bool Preferred, string Number);
public record ContactDetails(Email[]? Emails, PhoneNumber[]? PhoneNumbers);
public record KycItem(string Key, string? Value);
public record KycForm(KycItem[]? Items);
public record AggregatedKycData(string Ssn, string FirstName, string LastName,
    string Address, string? PhoneNumber, string? Email, string? TaxCountry, int? Income);
