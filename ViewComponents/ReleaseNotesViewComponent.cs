using Microsoft.AspNetCore.Mvc;
using RUNE.Services;

namespace RUNE.ViewComponents;

public sealed class ReleaseNotesViewComponent(IHomeCatalogService catalog) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() =>
        View(await catalog.GetReleaseNotesAsync(HttpContext.RequestAborted));
}
