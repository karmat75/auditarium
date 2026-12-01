// SPDX-License-Identifier: MIT
using Auditarium.Bll.Abstractions.Settings;
using Auditarium.Bll.Settings;

namespace Auditarium.Web.Components;

public sealed record PublicContact(string Name, string Email);

public static class PublicInformation
{
    public static async Task<PublicContact?> GetContactAsync(IApplicationSettingResolver settings, CancellationToken ct)
    {
        var name = (await settings.GetAsync(SettingDefinitions.ContactName, ct)).Value;
        var email = (await settings.GetAsync(SettingDefinitions.ContactEmail, ct)).Value;
        return string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ? null : new(name, email);
    }
}
