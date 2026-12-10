using System.IO;
using System.Runtime.CompilerServices;
using DiffEngine;
using Xunit;

namespace Necrofancy.PrepareProcedurally.Test;

public readonly ref struct ConstantRandSeed : IDisposable
{
    public ConstantRandSeed(int newSeed) => Rand.PushState(newSeed);
    public void Dispose() => Rand.PopState();
}

public static class ModuleInitializer
{
    [ModuleInitializer]
    public static void SetUpDiffReporters()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        DiffTools.AddTool(
            name: "Rider (Toolbox 2)",
            autoRefresh: false, isMdi: false, supportsText: true, requiresTarget: true,
            targetLeftArguments: (temp, target) => $"diff \"{target}\" \"{temp}\"",
            targetRightArguments: (temp, target) => $"diff \"{temp}\" \"{target}\"",
            exePath: Path.Combine(home, ".local/share/JetBrains/Toolbox/apps/rider/bin/rider.sh"),
            binaryExtensions: []);
        DiffTools.AddTool(
            name: "KDiff3 (Flatpak)",
            autoRefresh: false, isMdi: false, supportsText: true, requiresTarget: true,
            targetLeftArguments: (temp, target) => $"\"{target}\" \"{temp}\" --cs CreateBakFiles=0",
            targetRightArguments: (temp, target) => $"\"{temp}\" \"{target}\" --cs CreateBakFiles=0",
            exePath: Path.Combine(home, ".local/share/flatpak/exports/bin/org.kde.kdiff3"),
            binaryExtensions: []);
    }
}
