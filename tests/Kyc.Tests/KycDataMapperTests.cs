using Kyc.Api;
using Xunit;

namespace Kyc.Tests;

public class KycDataMapperTests
{
    private static readonly PersonalDetails Personal = new("Test", "Customer", "Test address");

    [Fact]
    public void MapsCustomerDataCorrectly()
    {
        var result = KycDataMapper.Map("test-id", Personal, null,
            new([new("tax_country", "SE"), new("annual_income", "550000")]));
        Assert.Equal("test-id", result.Ssn);
        Assert.Equal("Test", result.FirstName);
        Assert.Equal("Customer", result.LastName);
        Assert.Equal("Test address", result.Address);
        Assert.Equal("SE", result.TaxCountry);
        Assert.Equal(550000, result.Income);
    }

    [Fact]
    public void SelectsPreferredEmail()
    {
        var result = KycDataMapper.Map("test-id", Personal,
            new([new(false, "first@example.test"), new(true, "preferred@example.test")], null), null);
        Assert.Equal("preferred@example.test", result.Email);
    }

    [Fact]
    public void SelectsPreferredPhoneNumber()
    {
        var result = KycDataMapper.Map("test-id", Personal,
            new(null, [new(false, "first"), new(true, "preferred")]), null);
        Assert.Equal("preferred", result.PhoneNumber);
    }

    [Fact]
    public void ReturnsNullWhenTaxCountryIsMissing() =>
        Assert.Null(KycDataMapper.Map("test-id", Personal, null,
            new([new("nationality", "Sweden")])).TaxCountry);

    [Theory]
    [InlineData("unknown")]
    [InlineData("999999999999")]
    [InlineData(null)]
    public void ReturnsNullWhenIncomeIsInvalid(string? value) =>
        Assert.Null(KycDataMapper.Map("test-id", Personal, null,
            new([new("annual_income", value)])).Income);

    [Fact]
    public void HandlesMissingKycForm()
    {
        var result = KycDataMapper.Map("test-id", Personal, null, null);
        Assert.Null(result.TaxCountry);
        Assert.Null(result.Income);
        Assert.Null(result.Email);
        Assert.Null(result.PhoneNumber);
    }
}
