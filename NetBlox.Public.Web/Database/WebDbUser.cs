using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace NetBlox.Public.Web.Database;

public class WebDbUser
{
    public long Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string PasswordSalt { get; set; } = "";
    public long CreatedTimestamp { get; set; } = 0;
    public long LastLoggedInTimestamp { get; set; } = 0;
    public WebDbUserStatus UserStatus { get; set; }
    public WebDbUserAdministrativeRightsFlags AdministrativeRightsFlags { get; set; }
    public WebDbUserSecondary? UserSecondary
    {
        get => _lazyLoader.Load(this, ref _userSecondary);
        set => _userSecondary = value;
    }

    private WebDbUserSecondary? _userSecondary;
    private readonly ILazyLoader? _lazyLoader;

    public WebDbUser() { }
    private WebDbUser(ILazyLoader lazyLoader)
    {
        _lazyLoader = lazyLoader;
    }

    public WebBrickColor GetPlayerColor()
    {
        return WebBrickColor.AllBrickColors[Math.Abs(Id) % WebBrickColor.AllBrickColors.Length];
    }
}