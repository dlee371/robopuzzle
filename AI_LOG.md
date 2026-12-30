# AI log

A factual record of what went wrong while building this project with AI, how it was found, and what fixed it.

## Entries

### 2026-12-30: The project template used a package with a known vulnerability

- **What went wrong:** The Blazor template installed version 10.0.10 of its packages, which pulled in `Microsoft.Extensions.Validation` 10.0.10. That version has a high-severity security advisory (GHSA-rqwp-67g9-2w53).
- **How it was found:** The first `dotnet build` printed warning NU1903.
- **What fixed it:** Updating the Blazor packages to 10.0.16, before the first commit. The warning no longer appears.
