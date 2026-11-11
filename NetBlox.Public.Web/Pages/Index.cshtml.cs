using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NetBlox.Public.Web.Pages;

public class IndexModel : PageModel
{
    private readonly WebDatabase _context;

    public IndexModel(WebDatabase context)
    {
        _context = context;
    }

    public void OnGet()
    {
    }
}
