using System.Text.RegularExpressions;
using HealthcareClaimsApi.Models;

namespace HealthcareClaimsApi.Services;

public interface IClaimValidationService
{
    ValidationSummary ValidateClaims(IEnumerable<Claim> claims);
    bool IsValidClaim(Claim claim);
}

public class ClaimValidationService : IClaimValidationService
{
    private static readonly Regex DiagnosisCodeRegex = new Regex(@"^[A-Za-z]\d{2,4}$", RegexOptions.Compiled);

    public ValidationSummary ValidateClaims(IEnumerable<Claim> claims)
    {
        var claimsList = claims.ToList();
        var validClaims = claimsList.Where(IsValidClaim).ToList();

        return new ValidationSummary
        {
            TotalClaims = claimsList.Count,
            ValidClaims = validClaims.Count,
            InvalidClaims = claimsList.Count - validClaims.Count,
            TotalApprovedAmount = validClaims
                .Where(c => c.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
                .Sum(c => c.Amount)
        };
    }

    public bool IsValidClaim(Claim claim)
    {
        if (claim.Amount <= 0)
            return false;

        if (string.IsNullOrWhiteSpace(claim.DiagnosisCode))
            return false;

        return DiagnosisCodeRegex.IsMatch(claim.DiagnosisCode);
    }
}
