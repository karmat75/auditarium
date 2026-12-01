// SPDX-License-Identifier: MIT
using System.Text.Json;

namespace Auditarium.Web.Components;

public sealed record PackageInventoryItem(string Name, string Version, string Host, string Kind);

public static class PackageInventory
{
    public static IReadOnlyList<PackageInventoryItem> Load()
    {
        var items = new List<PackageInventoryItem>();
        Read("Web", items);
        Read("Api", items);
        return items.OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.Host, StringComparer.Ordinal).ToArray();
    }

    private static void Read(string host, List<PackageInventoryItem> items)
    {
        var assembly = typeof(PackageInventory).Assembly;
        using var stream = assembly.GetManifestResourceStream($"Auditarium.Web.PackageLock.{host}")
            ?? throw new InvalidOperationException($"Package lock for {host} is missing.");
        using var document = JsonDocument.Parse(stream);
        foreach (var framework in document.RootElement.GetProperty("dependencies").EnumerateObject())
        {
            foreach (var package in framework.Value.EnumerateObject())
            {
                var kind = package.Value.GetProperty("type").GetString() ?? throw new InvalidOperationException("Package type is missing.");
                if (kind == "Project") continue;
                var version = package.Value.GetProperty("resolved").GetString() ?? throw new InvalidOperationException("Package version is missing.");
                items.Add(new PackageInventoryItem(package.Name, version, host == "Api" ? "API" : host, kind == "Direct" ? "Direkt" : "Indirekt"));
            }
        }
    }
}
