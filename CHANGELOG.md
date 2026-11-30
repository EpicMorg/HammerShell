# Changelog

## [0.2.0] - 2026-11-30

- `ShellSession.Begin(channel, mapName, fileVersion, liveVersion)`: if Hammer refuses the saved `mapversion` (and ±1),
  asks `liveVersion` for the version Hammer currently holds (e.g. from a fresh File > Export of the open document) and
  tries it (and ±1). Contributed by [@RedyRT](https://github.com/RedyRT) in
  [EpicMorg/Hammer-MCP#2](https://github.com/EpicMorg/Hammer-MCP/pull/2). The 0.1.0 overload stays unchanged.

## [0.1.0] - 2026-11-23

First release: the shell channel client extracted from Hammer-MCP, package `EpicMorg.HammerShell.Client` (namespace `HammerShell.Client`).

- `ShellChannel`: finds `Worldcraft_ShellMessageWnd` (or a window you pass) and sends one command over
  `WM_COPYDATA` in the system ANSI code page; `Ok` / `Rejected` / `NotRunning`.
- `ShellSession`: closes a stale session, opens one for the saved `mapversion` (also +1 / −1), `session_end` on dispose.
- `ShellCommands`: every command of the Source SDK sender, numbers with a decimal point in any culture, double quotes
  in keyvalues refused.
- Targets .NET 8 and .NET 10, Windows only.
- `docs/shell-channel.md` (EN / RU): the shell channel reference, moved here from Hammer-MCP.
