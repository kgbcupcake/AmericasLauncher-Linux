// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>
/// The builds waiting for a shader preload, in the order they were added (each once). A preload needs the graphics
/// card and the exe's place in the game folder for itself, so they run one after another, and never beside the game.
/// </summary>
public sealed class PreloadQueue
{
    private readonly List<string> _waiting = new();

    public int Count => _waiting.Count;

    public bool Contains(string sha256) => _waiting.Contains(sha256);

    /// <summary>False when it was waiting already.</summary>
    public bool Add(string sha256)
    {
        if (sha256.Length == 0 || _waiting.Contains(sha256)) return false;
        _waiting.Add(sha256);
        return true;
    }

    public bool Remove(string sha256) => _waiting.Remove(sha256);

    public void Clear() => _waiting.Clear();

    /// <summary>
    /// Takes the next build that <paramref name="stillNeeded"/> says yes to; the ones before it that it says no to
    /// (deleted, or preloaded in the meantime) are dropped. Null when none is left.
    /// </summary>
    public string? Next(Func<string, bool> stillNeeded)
    {
        while (_waiting.Count > 0)
        {
            var sha = _waiting[0];
            _waiting.RemoveAt(0);
            if (stillNeeded(sha)) return sha;
        }
        return null;
    }
}
