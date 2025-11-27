using HealthcareClaimsApi.Models;
using HealthcareClaimsApi.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<IClaimValidationService, ClaimValidationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/claims/validate", ([FromBody] List<Claim> claims, IClaimValidationService validationService) =>
{
    if (claims == null || !claims.Any())
    {
        return Results.BadRequest("No claims provided");
    }

    var summary = validationService.ValidateClaims(claims);
    return Results.Ok(summary);
})
.WithName("ValidateClaims");

app.Run();
