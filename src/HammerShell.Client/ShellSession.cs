using System.Runtime.Versioning;

namespace HammerShell.Client;

/// <summary>
/// An edit session on the map open in Hammer. Rules found live (H++ 8873 x64, 2026-11-10):
/// nested session_begin is refused, so a stale session is closed first; the accepted version is the saved
/// .vmf mapversion, occasionally +1; Ctrl+S inside a session keeps it open.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class ShellSession : IDisposable
{
    private static readonly int[] VersionOffsets = [0, 1, -1];

    private readonly ShellChannel _channel;

    public string MapName { get; }
    public int AcceptedVersion { get; }
    public bool IsOpen { get; private set; }

    private ShellSession(ShellChannel channel, string mapName, int acceptedVersion)
    {
        _channel = channel;
        MapName = mapName;
        AcceptedVersion = acceptedVersion;
        IsOpen = true;
    }

    /// <summary>Opens a session for the saved .vmf; returns null if Hammer refuses every candidate version.</summary>
    public static ShellSession? Begin(ShellChannel channel, string mapName, int fileVersion) =>
        Begin(channel, mapName, fileVersion, null);

    /// <summary>
    /// Opens a session: tries the saved .vmf version (and ±1), then, if Hammer refused them all, the version reported
    /// by <paramref name="liveVersion"/> (and ±1) - e.g. the mapversion of a fresh File > Export of the open document,
    /// which can run ahead of the saved file. Returns null if Hammer refuses every candidate.
    /// </summary>
    public static ShellSession? Begin(ShellChannel channel, string mapName, int fileVersion, Func<int?>? liveVersion)
    {
        channel.Send(ShellCommands.SessionEnd()); // close a session left open by someone else
        if (TryVersions(channel, mapName, fileVersion) is { } saved)
            return saved;
        return liveVersion?.Invoke() is { } live ? TryVersions(channel, mapName, live) : null;
    }

    private static ShellSession? TryVersions(ShellChannel channel, string mapName, int baseVersion)
    {
        foreach (var offset in VersionOffsets)
        {
            var version = baseVersion + offset;
            if (channel.Send(ShellCommands.SessionBegin(mapName, version)) == ShellResult.Ok)
                return new ShellSession(channel, mapName, version);
        }
        return null;
    }

    public ShellResult Send(string command) =>
        IsOpen ? _channel.Send(command) : throw new InvalidOperationException("session is closed");

    public void Dispose()
    {
        if (!IsOpen)
            return;
        _channel.Send(ShellCommands.SessionEnd());
        IsOpen = false;
    }
}
