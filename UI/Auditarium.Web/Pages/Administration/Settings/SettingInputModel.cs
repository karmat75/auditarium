// SPDX-License-Identifier: MIT
using System.ComponentModel.DataAnnotations;

namespace Auditarium.Web.Pages.Administration.Settings;

public sealed class SettingInputModel
{
    [Required] public string Key { get; set; } = string.Empty;
    public string? Value { get; set; }
    public long ConcurrencyVersion { get; set; }
}
