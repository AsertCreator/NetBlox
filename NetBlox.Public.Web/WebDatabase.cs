using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace NetBlox.Public.Web;

public class WebDatabase : DbContext
{
    public DbSet<WebDbUser> Users { get; set; }

    public WebDatabase(DbContextOptions<WebDatabase> options) : base(options) { }

    public enum CreateUserError
    {
        UsernameAlreadyTaken, UsernameInvalid, PasswordTooWeak, InternalFailure
    }

    public WebDbUser? TryCreateUser(string username, string password, ref CreateUserError createUserError)
    {
        try
        {
            lock (Users)
            {
                username = username.TrimStart().TrimEnd();

                if (!WebValidation.ValidateUsername(username))
                {
                    createUserError = CreateUserError.UsernameInvalid;
                    return null;
                }   
                if (!WebValidation.ValidatePassword(password))
                {
                    createUserError = CreateUserError.PasswordTooWeak;
                    return null;
                }
                if (Users.Any(x => x.Username == username))
                {
                    createUserError = CreateUserError.UsernameAlreadyTaken;
                    return null;
                }   
                
                WebDbUser user = new WebDbUser();
                user.Username = username;
                user.CreatedTimestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
                user.LastLoggedInTimestamp = user.CreatedTimestamp;

                WebAuthentication.ResetPasswordFor(user, password);

                Users.Add(user);
                SaveChanges();

                Trace.TraceInformation("Created new user: \"" + username + "\", id: \"" + user.Id + "\"");

                return user;
            }
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to create a new user: " + ex.GetType() + ", msg: " + ex.Message);
            createUserError = CreateUserError.InternalFailure;
            return null;
        }
    }
}