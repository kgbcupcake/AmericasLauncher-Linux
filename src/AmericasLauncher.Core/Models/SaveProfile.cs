// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

/// <summary>A private data root for one runner. Id stays fixed when Name changes.</summary>
public sealed class SaveProfile
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string RunnerId { get; set; } = "";
    public string Name { get; set; } = "";
}
