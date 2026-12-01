// SPDX-License-Identifier: MIT
using Auditarium.Bll.Abstractions.Settings;
using Auditarium.Bll.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Auditarium.Web.Pages;

[AllowAnonymous]
public sealed class PrivacyModel(IApplicationSettingResolver settings) : PageModel
{
    public string Notice { get; private set; } = string.Empty;

    public async Task OnGetAsync(CancellationToken ct)
        => Notice = (await settings.GetAsync(SettingDefinitions.PrivacyNotice, ct)).Value;
}
