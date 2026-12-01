// SPDX-License-Identifier: MIT
using Auditarium.Bll.Features.Catalog;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Auditarium.Web.Pages.Documents;

[Authorize]
public sealed class CreateModel(IMediator mediator) : PageModel
{
    [BindProperty] public DocumentInputModel Input { get; set; } = new();
    [TempData] public string? StatusMessage { get; set; }
    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid) return Page();
        var result = await mediator.Send(new CreateDocumentCommand(Input.ToBll()), ct);
        if (!result.IsSuccess) { result.ApplyTo(ModelState); return Page(); }
        StatusMessage = "Das Regelwerk wurde angelegt.";
        return RedirectToPage("Details", new { id = result.Value });
    }
}
