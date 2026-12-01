// SPDX-License-Identifier: MIT
using Auditarium.Bll.Features.Catalog;
using Auditarium.Bll.Abstractions.Identity;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Auditarium.Web.Pages;

namespace Auditarium.Web.Pages.Documents;

[Authorize]
public sealed class DetailsModel(IMediator mediator, ICurrentActor actor, IPermissionEvaluator permissionEvaluator) : PageModel
{
    [BindProperty] public string? NewCatalogNotes { get; set; }
    [BindProperty] public SoftDeleteInputModel DeleteInput { get; set; } = new();
    [TempData] public string? StatusMessage { get; set; }
    public DocumentDetails? Document { get; private set; }
    public IReadOnlyList<CatalogVersionListItem> Catalogs { get; private set; } = [];
    public bool CanDelete { get; private set; }
    public async Task<IActionResult> OnGetAsync(long id, CancellationToken ct) => await LoadAsync(id, ct);
    public async Task<IActionResult> OnPostCreateCatalogAsync(long id, CancellationToken ct)
    {
        if (!ModelState.IsValid) return await LoadAsync(id, ct);
        var result = await mediator.Send(new CreateCatalogVersionCommand(id, NewCatalogNotes), ct);
        if (result.IsSuccess) return RedirectToPage("Catalog", new { id = result.Value });
        result.ApplyTo(ModelState); return await LoadAsync(id, ct);
    }
    public async Task<IActionResult> OnPostDeleteAsync(long id, CancellationToken ct)
    {
        if (!ModelState.IsValid) return await LoadAsync(id, ct);
        var result = await mediator.Send(new DeleteDocumentCommand(id, DeleteInput.Reason, DeleteInput.ConcurrencyVersion), ct);
        if (result.IsSuccess) { StatusMessage = "Das Regelwerk wurde gelöscht."; return RedirectToPage("Index"); }
        result.ApplyTo(ModelState); return await LoadAsync(id, ct);
    }
    private async Task<IActionResult> LoadAsync(long id, CancellationToken ct)
    {
        var document = await mediator.Send(new GetDocumentQuery(id), ct);
        if (!document.IsSuccess) { document.ApplyTo(ModelState); return Page(); }
        Document = document.Value!;
        if (!Request.Method.Equals("POST", StringComparison.OrdinalIgnoreCase)) DeleteInput.ConcurrencyVersion = Document.ConcurrencyVersion;
        CanDelete = actor.UserId is { } userId && await permissionEvaluator.HasPermissionAsync(userId, "Documents.Delete", ct);
        var catalogs = await mediator.Send(new ListCatalogVersionsQuery(id), ct);
        if (!catalogs.IsSuccess) catalogs.ApplyTo(ModelState); else Catalogs = catalogs.Value!;
        return Page();
    }
}
