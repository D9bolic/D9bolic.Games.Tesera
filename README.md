# Games.Tesera

**Browser-based game-runner tooling for tabletop board games, with a Tesera board-game catalog client.**

TableTop is a supporting tool for running board game sessions. It connects to the [Tesera](https://tesera.ru) board game catalog API to retrieve game data and provides a Blazor Server interface for game-running utilities. The scope of this product is narrower than Characters and Scenarios — it focuses on board game tooling rather than RPG content.

## What's inside

- `D9bolic.Tabletop.API.Tesera.Client` — typed client for the Tesera catalog API
- `D9bolic.TableTop.UI.Blazor` — Blazor Server game-runner interface

## Depends on (submodules)

- [Api.Prototyping](https://github.com/D9bolic/D9bolic.Api.Prototyping), [Components.UI.Blazor](https://github.com/D9bolic/D9bolic.Components.UI.Blazor), [Identity](https://github.com/D9bolic/D9bolic.Identity)

## Build

```bash
git clone --recursive https://github.com/D9bolic/D9bolic.Games.Tesera.git
cd D9bolic.Games.Tesera
dotnet build Games.Tesera.sln -c Release
```

---

Part of the [D9bolic](https://github.com/D9bolic) suite. See [`docs/TableTop.md`](docs/TableTop.md) for the full reference."})