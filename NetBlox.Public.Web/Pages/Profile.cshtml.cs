using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NetBlox.Public.Web.Database;

namespace NetBlox.Public.Web.Pages;

public class ProfileModel : PageModel
{
    public WebDbUser? ObservedUser;

    private readonly WebDatabase _context;

    public ProfileModel(WebDatabase context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        if (!long.TryParse((string)RouteData.Values["id"]!, out long userId))
        {
            ViewData["Title"] = "Profile Viewer";
            return NotFound();
        }

        WebDbUser? webDbUser = _context.Users.Find(userId);
        if (webDbUser == null)
        {
            ViewData["Title"] = "Profile Viewer";
            return NotFound();
        }
        else
        {
            ViewData["Title"] = webDbUser.Username + "'s profile";
        }

        ObservedUser = webDbUser;

        return Page();
    }
}
