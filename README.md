# Healthcare Claims Processor API

## Overview
This project is a small API for validating healthcare claims and generating summary reports based on predefined business rules.

## Requirements
- .NET 6 SDK or higher
- xUnit for tests


## Validation Rules
1. **Claim Amount**: Must be greater than 0
2. **Diagnosis Code**: Must start with a letter (A-Z) and have 2-4 digits (e.g., "A01", "B123", "Z9999")

## How to Build
```bash
dotnet build
```

## How to Run
```bash
dotnet run --project HealthcareClaimsApi
```

API will be available at `http://localhost:5000/claims/validate`

## How to Test
Run all unit tests:
```bash
dotnet test
```

Run tests with detailed output:
```bash
dotnet test --verbosity detailed
```

## Testing Coverage

The test suite covers:
- Valid claim validation
- Invalid diagnosis code patterns
- Invalid amounts (zero and negative)
- Mixed valid and invalid claims
- Total approved amount calculation (only for valid, approved claims)
- Edge cases (empty lists, all invalid claims)

## Architecture

This solution uses:
- **Minimal API**: Lightweight endpoint configuration in Program.cs
- **Dependency Injection**: Service registration for ClaimValidationService
- **Interface-based design**: IClaimValidationService for testability
- **Regex validation**: Compiled regex for efficient diagnosis code validation
- **In-memory processing**: No database or external dependencies
