# TODO IMPROVEMENTS

> Last updated: 2026-12-25

## Pending Changes

### The API starts in production with the public example signing key
- **Category:** Bug
- **Flagged by:** Dev Sr, Arquiteto de Software
- **What:** Refuse to start outside development when the JWT signing key is still the example value.
- **Where:** `src/BackTemplate.Api/Program.cs`, `appsettings.json`, `docker-compose.yml`
- **Why:** The example key is in this repository. A deployment that forgets to replace it accepts tokens anyone can sign.
- **Risk:** A deployment running today with the example key would stop starting until the key is replaced.
- **Effort:** Low

### `Microsoft.EntityFrameworkCore.Design` brings a package with known flaws
- **Category:** Dependency
- **Flagged by:** Engenheiro de Software
- **Source:** https://github.com/advisories/GHSA-846f-f764-76mx
- **What:** Update the EF Core packages together once checked, so `System.Security.Cryptography.Pkcs` 9.0.0 goes away.
- **Where:** `src/BackTemplate.Api/BackTemplate.Api.csproj`
- **Why:** Every build prints the warning. The package is used by the migration tools only and is not in the published API.
- **Risk:** EF Core and Npgsql have to move together.
- **Effort:** Low
