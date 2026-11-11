namespace NetBlox.Public.Web;

public class WebDbUser
{
    public long Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string PasswordSalt { get; set; } = "";
    public long CreatedTimestamp { get; set; } = 0;
    public long LastLoggedInTimestamp { get; set; } = 0;
}