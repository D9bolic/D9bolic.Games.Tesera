# TableTop

**Browser-based game-runner tooling for tabletop board games, with a Tesera board-game catalog client.**

---

## Business Purpose

TableTop is a supporting tool for running board game sessions. It connects to the [Tesera](https://tesera.ru) board game catalog API to retrieve game data and provides a Blazor Server interface for game-running utilities. The scope of this product is narrower than Characters and Scenarios — it focuses on board game tooling rather than RPG content.

**Who uses it:**
- Board game players / game runners — access game information and session aids

---

## Key Features

The feature set of TableTop is limited based on available code evidence:
- Server-rendered Blazor UI for board game tooling
- Integration with Tesera board game catalog (`D9bolic.Tabletop.API.Tesera.Client`)
- Board game collection browser: add/remove games, sync with Tesera, responsive list + detail layout

- SSO-protected: every page requires an authenticated D9bolic Identity user (cookie + OIDC auth-code + PKCE)

---

## Technical Architecture

### Projects

| Project | Role |
|---------|------|
| `D9bolic.TableTop.UI.Blazor` | Blazor Server application (no Client/WASM split) |
| `D9bolic.Tabletop.API.Tesera.Client` | Generated HTTP client for the Tesera board game API |

The UI uses interactive **Server** components only (no WASM). It calls `WithRenderingDependencies()` for its rendering service wiring.

### External Integration

**Tesera** (`tesera.ru`): board game catalog. `D9bolic.Tabletop.API.Tesera.Client` provides a typed HTTP client for catalog lookups.

### Canvas Integration

The monorepo contains `D9bolic.UI.Blazor.Extensions.Canvas` and `D9bolic.UI.Extensions.Blazor.Canvas.JS`, but neither is referenced by `D9bolic.TableTop.UI.Blazor.csproj`. Canvas rendering is not part of this project's current build.

### Auth

Standard D9bolic UI SSO (same pattern as TimeManagement UI):

- `AddD9bolicUserContextAuth` from `D9bolic.Identity.Client` — cookie default scheme + OIDC (`tabletop.ui` client, auth-code + PKCE) challenge scheme.
- Authorization `FallbackPolicy` = `RequireAuthenticatedUser` — every endpoint is closed by default; anonymous requests get a 302 to Identity.
- `Routes.razor` uses `AuthorizeRouteView` + `RedirectToLogin` (from `D9bolic.UI.Blazor.Controls`) for interactive-navigation auth loss.
- `/login` (GET, OIDC challenge) and `/logout` (POST, cookie + end_session sign-out) minimal endpoints.
- The `tabletop.ui` client is seeded by Identity.API (`SeedDefaultScopesSetup`) with **no API scopes** — the UI calls no D9bolic APIs, so only `openid`/`profile`/`email` are requested.
- Config via `ITableTopUiAuthConfig` (Generator.Configuration): env vars `D9bolic.TableTop.UI.Blazor.Identity.Authority` and `D9bolic.TableTop.UI.Blazor.Seed.TableTopUi.Secret` (written to `/etc/d9bolic/tabletop-ui.env` by `scripts/setup-env.sh`).

---

## Deployment

| Item | Value |
|------|-------|
| CI pipeline | `.azure-pipelines/tabletop-ui.yml` (build on `Local` pool, deploy on `VM` pool) |
| Service unit | `d9bolic-tabletop-ui` |
| Install path | `/opt/d9bolic/tabletop-ui/` |
| Port | **7841** (HTTPS, from `appsettings.Azure.json`) |

The pipeline triggers on `develop` pushes touching the UI, `D9bolic.Identity.Client`, `D9bolic.Tabletop.API.Tesera.Client`, `D9bolic.UI.Blazor.Controls`, or `D9bolic.Generator.Configuration`, publishes self-contained linux-x64 via the `Azure` publish profile, and replaces `/opt/d9bolic/tabletop-ui` through the shared `build-deploy-linux-systemd.yml` template.

---

## Notes on Documentation Coverage

The only routed page is `Components/Pages/Games.razor` — the board game collection browser (add / remove / sync games). Additional component subdirectories: `Components/Collection/` (game list items and detail), `Components/Dialogs/`, and `Components/Layout/`. The project also contains a `Chrome/` directory with Selenium WebDriver binaries used for scraping or automated sync.

The canvas libraries (`D9bolic.UI.Blazor.Extensions.Canvas`, `D9bolic.UI.Extensions.Blazor.Canvas.JS`) exist in the monorepo but are **not** referenced by `D9bolic.TableTop.UI.Blazor.csproj`. Canvas rendering is therefore not part of this project's current build; the project uses MudBlazor, Radzen, and Blazorise for its UI.
