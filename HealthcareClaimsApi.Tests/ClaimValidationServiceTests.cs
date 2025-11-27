using HealthcareClaimsApi.Models;
using HealthcareClaimsApi.Services;

namespace HealthcareClaimsApi.Tests;

public class ClaimValidationServiceTests
{
    private readonly ClaimValidationService _service;

    public ClaimValidationServiceTests()
    {
        _service = new ClaimValidationService();
    }

    [Fact]
    public void IsValidClaim_ValidClaim_ReturnsTrue()
    {
        var claim = new Claim
        {
            Id = 1,
            Provider = "Clinic A",
            Amount = 100.50m,
            DiagnosisCode = "A01",
            Status = "Approved"
        };

        var result = _service.IsValidClaim(claim);

        Assert.True(result);
    }

    [Theory]
    [InlineData("A01")]
    [InlineData("B123")]
    [InlineData("Z9999")]
    [InlineData("a99")]
    public void IsValidClaim_ValidDiagnosisCode_ReturnsTrue(string diagnosisCode)
    {
        var claim = new Claim
        {
            Id = 1,
            Provider = "Clinic A",
            Amount = 100.50m,
            DiagnosisCode = diagnosisCode,
            Status = "Approved"
        };

        var result = _service.IsValidClaim(claim);

        Assert.True(result);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("A1")]
    [InlineData("AB123")]
    [InlineData("A12345")]
    [InlineData("")]
    [InlineData("1A23")]
    public void IsValidClaim_InvalidDiagnosisCode_ReturnsFalse(string diagnosisCode)
    {
        var claim = new Claim
        {
            Id = 1,
            Provider = "Clinic A",
            Amount = 100.50m,
            DiagnosisCode = diagnosisCode,
            Status = "Approved"
        };

        var result = _service.IsValidClaim(claim);

        Assert.False(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    [InlineData(-100.50)]
    public void IsValidClaim_InvalidAmount_ReturnsFalse(decimal amount)
    {
        var claim = new Claim
        {
            Id = 1,
            Provider = "Clinic A",
            Amount = amount,
            DiagnosisCode = "A01",
            Status = "Approved"
        };

        var result = _service.IsValidClaim(claim);

        Assert.False(result);
    }

    [Fact]
    public void ValidateClaims_MixedClaims_ReturnsCorrectSummary()
    {
        var claims = new List<Claim>
        {
            new Claim
            {
                Id = 1,
                Provider = "Clinic A",
                Amount = 100.50m,
                DiagnosisCode = "A01",
                Status = "Approved"
            },
            new Claim
            {
                Id = 2,
                Provider = "Clinic B",
                Amount = -50,
                DiagnosisCode = "123",
                Status = "Pending"
            }
        };

        var result = _service.ValidateClaims(claims);

        Assert.Equal(2, result.TotalClaims);
        Assert.Equal(1, result.ValidClaims);
        Assert.Equal(1, result.InvalidClaims);
        Assert.Equal(100.50m, result.TotalApprovedAmount);
    }

    [Fact]
    public void ValidateClaims_OnlyApprovedClaimsInTotal_ReturnsCorrectAmount()
    {
        var claims = new List<Claim>
        {
            new Claim
            {
                Id = 1,
                Provider = "Clinic A",
                Amount = 100.50m,
                DiagnosisCode = "A01",
                Status = "Approved"
            },
            new Claim
            {
                Id = 2,
                Provider = "Clinic B",
                Amount = 200m,
                DiagnosisCode = "B99",
                Status = "Pending"
            },
            new Claim
            {
                Id = 3,
                Provider = "Clinic C",
                Amount = 150m,
                DiagnosisCode = "C123",
                Status = "Approved"
            }
        };

        var result = _service.ValidateClaims(claims);

        Assert.Equal(3, result.TotalClaims);
        Assert.Equal(3, result.ValidClaims);
        Assert.Equal(0, result.InvalidClaims);
        Assert.Equal(250.50m, result.TotalApprovedAmount);
    }

    [Fact]
    public void ValidateClaims_EmptyList_ReturnsZeroSummary()
    {
        var claims = new List<Claim>();

        var result = _service.ValidateClaims(claims);

        Assert.Equal(0, result.TotalClaims);
        Assert.Equal(0, result.ValidClaims);
        Assert.Equal(0, result.InvalidClaims);
        Assert.Equal(0, result.TotalApprovedAmount);
    }

    [Fact]
    public void ValidateClaims_AllInvalidClaims_ReturnsCorrectSummary()
    {
        var claims = new List<Claim>
        {
            new Claim
            {
                Id = 1,
                Provider = "Clinic A",
                Amount = -100m,
                DiagnosisCode = "A01",
                Status = "Approved"
            },
            new Claim
            {
                Id = 2,
                Provider = "Clinic B",
                Amount = 100m,
                DiagnosisCode = "123",
                Status = "Pending"
            }
        };

        var result = _service.ValidateClaims(claims);

        Assert.Equal(2, result.TotalClaims);
        Assert.Equal(0, result.ValidClaims);
        Assert.Equal(2, result.InvalidClaims);
        Assert.Equal(0, result.TotalApprovedAmount);
    }

    [Fact]
    public void ValidateClaims_InvalidApprovedClaim_NotIncludedInTotal()
    {
        var claims = new List<Claim>
        {
            new Claim
            {
                Id = 1,
                Provider = "Clinic A",
                Amount = -100m,
                DiagnosisCode = "A01",
                Status = "Approved"
            }
        };

        var result = _service.ValidateClaims(claims);

        Assert.Equal(0, result.TotalApprovedAmount);
    }
}
