// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>A picture the player chose for a mod card is copied in, found again, replaced and removed.</summary>
public sealed class CustomModImagesTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-modimg-").FullName;
    private string Store => Path.Combine(_root, "store");

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string Picture(string name, int bytes = 10)
    {
        var path = Path.Combine(_root, name);
        File.WriteAllBytes(path, new byte[bytes]);
        return path;
    }

    [Fact]
    public void SavedPictureIsFoundUnderTheSameModWhateverThePunctuation()
    {
        var saved = CustomModImages.Set("local:phone_kit", Picture("a.png"), Store);
        Assert.Equal(saved, CustomModImages.Find("local:Phone-Kit", Store));
        Assert.Null(CustomModImages.Find("external:phone_kit", Store));
    }

    [Fact]
    public void CopyOutlivesTheOriginal()
    {
        var source = Picture("a.jpg");
        CustomModImages.Set("local:discord_rpc", source, Store);
        File.Delete(source);
        Assert.NotNull(CustomModImages.Find("local:discord_rpc", Store));
    }

    [Fact]
    public void NewPictureReplacesTheOldOneOfAnotherType()
    {
        CustomModImages.Set("local:mod", Picture("a.png"), Store);
        var second = CustomModImages.Set("local:mod", Picture("b.jpg"), Store);
        Assert.Equal(second, CustomModImages.Find("local:mod", Store));
        Assert.Single(Directory.GetFiles(Store));
    }

    [Fact]
    public void ClearRemovesIt()
    {
        CustomModImages.Set("local:mod", Picture("a.webp"), Store);
        CustomModImages.Clear("local:mod", Store);
        Assert.Null(CustomModImages.Find("local:mod", Store));
    }

    [Fact]
    public void RejectsNonPicturesAndHugeFiles()
    {
        Assert.Throws<InvalidDataException>(() => CustomModImages.Set("local:mod", Picture("a.exe"), Store));
        Assert.Throws<InvalidDataException>(() =>
            CustomModImages.Set("local:mod", Picture("big.png", (int)CustomModImages.MaxBytes + 1), Store));
        Assert.Null(CustomModImages.Find("local:mod", Store));
    }
}
