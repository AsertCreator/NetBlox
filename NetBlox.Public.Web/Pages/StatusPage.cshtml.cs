using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NetBlox.Public.Web.Pages;

public class StatusPageModel : PageModel
{
    public string OriginalPath { get; set; } = "";

    public void OnGet()
    {
        var statusCodeReExecuteFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        if (statusCodeReExecuteFeature != null)
            OriginalPath = statusCodeReExecuteFeature.OriginalPath;
    }
}
