// SPDX-License-Identifier: MIT
using Auditarium.Bll.Abstractions.Settings;
using Auditarium.Web.Components;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Auditarium.Web.Pages;

[AllowAnonymous]
public sealed class ContactModel(IApplicationSettingResolver settings) : PageModel
{
    public PublicContact? Contact { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        Contact = await PublicInformation.GetContactAsync(settings, ct);
        return Contact is null ? NotFound() : Page();
    }
}
