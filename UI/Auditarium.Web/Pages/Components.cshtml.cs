// SPDX-License-Identifier: MIT
using Auditarium.Web.Components;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Auditarium.Web.Pages;

[AllowAnonymous]
public sealed class ComponentsModel(IWebHostEnvironment environment) : PageModel
{
    public IReadOnlyList<PackageInventoryItem> Packages { get; private set; } = [];

    public void OnGet() => Packages = PackageInventory.Load();

    public IActionResult OnGetLicense(string name)
    {
        if (name == "auditarium")
        {
            var license = typeof(ComponentsModel).Assembly.GetManifestResourceStream("Auditarium.Web.License")
                ?? throw new InvalidOperationException("Auditarium license is missing.");
            return File(license, "text/plain; charset=utf-8");
        }
        var path = name switch
        {
            "bootstrap-icons" => new[] { "bootstrap-icons", "1.13.1", "LICENSE" },
            "adminlte" => ["adminlte", "4.9.1", "LICENSE"],
            "tabulator" => ["tabulator", "6.5.0", "LICENSE"],
            _ => null
        };
        if (path is null) return NotFound();
        return PhysicalFile(Path.Combine([environment.WebRootPath, "vendor", .. path]), "text/plain; charset=utf-8");
    }
}
