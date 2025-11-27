namespace HealthcareClaimsApi.Models;

public class ValidationSummary
{
    public int TotalClaims { get; set; }
    public int ValidClaims { get; set; }
    public int InvalidClaims { get; set; }
    public decimal TotalApprovedAmount { get; set; }
}
