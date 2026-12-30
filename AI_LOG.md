# AI log

A factual record of what went wrong while building this project with AI, how it was found, and what fixed it.

## Entries

### 2026-12-30: The project template used a package with a known vulnerability

- **What went wrong:** The Blazor template installed version 10.0.10 of its packages, which pulled in `Microsoft.Extensions.Validation` 10.0.10. That version has a high-severity security advisory (GHSA-rqwp-67g9-2w53).
- **How it was found:** The first `dotnet build` printed warning NU1903.
- **What fixed it:** Updating the Blazor packages to 10.0.16, before the first commit. The warning no longer appears.

### 2026-12-30: Wells that need two reagents were invisible

- **What went wrong:** On levels 5 and 8, wells needing two reagents showed their labels but no circle. The drawing code contained `A@Radius`, which Blazor's Razor syntax treats as an email address, so it printed the text instead of the number.
- **How it was found:** By looking at a screenshot. Scripted playthroughs of level 5 had already passed, because they checked results and not the drawing.
- **What fixed it:** Building the shape's path in C# code instead of inside the markup, then checking both levels by eye.
