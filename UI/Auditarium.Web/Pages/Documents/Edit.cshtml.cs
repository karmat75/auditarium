// SPDX-License-Identifier: MIT
using Auditarium.Bll.Features.Catalog;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Auditarium.Web.Pages.Documents;

[Authorize]
public sealed class EditModel(IMediator mediator) : PageModel
{
    [BindProperty] public DocumentInputModel Input { get; set; } = new();
    [TempData] public string? StatusMessage { get; set; }
    public long DocumentId { get; private set; }
    public bool DocumentFound { get; private set; }

    public async Task<IActionResult> OnGetAsync(long id, CancellationToken ct) => await LoadAsync(id, ct);

    public async Task<IActionResult> OnPostAsync(long id, CancellationToken ct)
    {
        if (!ModelState.IsValid) return await LoadAsync(id, ct);
        var result = await mediator.Send(new UpdateDocumentCommand(id, Input.ToBll(), Input.ConcurrencyVersion), ct);
        if (result.IsSuccess) { StatusMessage = "Das Regelwerk wurde gespeichert."; return RedirectToPage("Details", new { id }); }
        result.ApplyTo(ModelState);
        return await LoadAsync(id, ct);
    }

    private async Task<IActionResult> LoadAsync(long id, CancellationToken ct)
    {
        DocumentId = id;
        var document = await mediator.Send(new GetDocumentQuery(id), ct);
        if (!document.IsSuccess) { document.ApplyTo(ModelState); return Page(); }
        DocumentFound = true;
        if (!Request.Method.Equals("POST", StringComparison.OrdinalIgnoreCase)) Input = DocumentInputModel.From(document.Value!);
        return Page();
    }
}
