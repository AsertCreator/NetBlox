using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using NetBlox.Public.Web.Database;

namespace NetBlox.Public.Web;

public class WebAuthentication
{
    public required long UserId;
    public required bool IsGuest;
    public required string Username;
    public required DateTime AuthenticationExpiry;

    private static WebAuthentication cachedGuestAuthentication = new WebAuthentication()
    {
        UserId = -1,
        IsGuest = true,
        Username = "",
        AuthenticationExpiry = DateTime.Now.AddDays(1)
    };
    private static RSA? webAuthenticationCookieRsa;
    private static Dictionary<string, WebAuthentication> cachedWebAuthentications = [];

    private WebAuthentication() { }

    /// <summary>
    /// Creates a WebAuthentication object for usage in like server-side page rendering or something lmao
    /// </summary>
    public static WebAuthentication GetForRequest(WebDatabase webDatabase, HttpRequest httpRequest)
    {
        try
        {
            // first we check if the NBLT-1 cookie is present. if not then we make the user a guest

            if (!httpRequest.Cookies.TryGetValue("NBLT-1", out string? nbltSerialized))
                return cachedGuestAuthentication;

            // then we check if it's cached, if so return an already existing WebAuthentication object

            if (cachedWebAuthentications.TryGetValue(nbltSerialized, out WebAuthentication? webAuthentication))
            {
                DateTime dateTime = DateTime.Now;
                if (webAuthentication.AuthenticationExpiry < dateTime)
                {
                    cachedWebAuthentications.Remove(nbltSerialized);
                    return cachedGuestAuthentication;
                }
                return webAuthentication;
            }

            // if not then we check the cookie. te cookit is signed and has an expiry date.
            
            if (!ParseAuthenticationCookie(nbltSerialized, out long cookieParsed_userId, out _))
                return cachedGuestAuthentication;

            WebDbUser? potentialDbUser = webDatabase.Users.Find(cookieParsed_userId);
            
            if (potentialDbUser == null)
                return cachedGuestAuthentication; // the cookie refers to a user that doesn't exist anymore
            
            // the cookie is correct

            WebAuthentication newWebAuthentication = new WebAuthentication()
            {
                UserId = cookieParsed_userId,
                IsGuest = false,
                Username = potentialDbUser.Username,
                AuthenticationExpiry = DateTime.Now.AddMonths(6)
            };

            cachedWebAuthentications[nbltSerialized] = newWebAuthentication;

            return newWebAuthentication;
        }
        catch (Exception ex)
        {
            Trace.TraceWarning("Exception while generating WebAuthentication: " + ex.GetType() + ", msg: " + ex.Message);
            return cachedGuestAuthentication;
        }
    }
    /// <summary>
    /// Parses an authentication cookie. If it's malformed/fradulent it returns false and sets default output values.
    /// </summary>
    public static bool ParseAuthenticationCookie(string cookie, out long userId, out DateTime internalExpiryDate)
    {
        string nbltCookieData = cookie.Substring(0, cookie.IndexOf(';'));
        string nbltCookieSignature = cookie.Substring(cookie.IndexOf(';') + 1);

        byte[] cookieData = Convert.FromBase64String(nbltCookieData);
        byte[] cookieSignature = Convert.FromBase64String(nbltCookieSignature);

        EnsureRSAExists();

        if (!webAuthenticationCookieRsa.VerifyData(cookieData, cookieSignature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
        {
            // so the cookie is fradulent
            userId = -1;
            internalExpiryDate = DateTime.MinValue;
            return false;
        }

        string cookieDataAsString = Encoding.UTF8.GetString(cookieData);
        string[] cookieDataAsStringComponents = cookieDataAsString.Split(';');

        userId = -1;
        internalExpiryDate = DateTime.MinValue;

        if (long.TryParse(cookieDataAsStringComponents[0], out long expiryTimestamp))
            internalExpiryDate = DateTimeOffset.FromUnixTimeSeconds(expiryTimestamp).UtcDateTime;
        long.TryParse(cookieDataAsStringComponents[1], out userId);
        
        if (userId == -1 || DateTime.Now > internalExpiryDate)
        {
            // so the cookie is expired or wrong
            userId = -1;
            internalExpiryDate = DateTime.MinValue;
            return false;
        }

        return true;
    }
    /// <summary>
    /// Creates a new authentication cookie for a user of the specified ID for 6 months from now. Requires no password, so
    /// please use it wisely.
    /// </summary>
    public static string GenerateCookieForUserWithoutAuthentication(long userId)
    {
        EnsureRSAExists();
        
        DateTime cookieExpiry = DateTime.Now.AddMonths(6);
        string cookieData = new DateTimeOffset(cookieExpiry).ToUnixTimeSeconds() + ";" + userId;
        byte[] cookieDataAsBytes = Encoding.UTF8.GetBytes(cookieData);
        byte[] cookieSignature = webAuthenticationCookieRsa.SignData(cookieDataAsBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

        string cookieDataAsBase64 = Convert.ToBase64String(cookieDataAsBytes);
        string cookieSignatureAsBase64 = Convert.ToBase64String(cookieSignature);

        return cookieDataAsBase64 + ";" + cookieSignatureAsBase64;
    }
    /// <summary>
    /// Handles authorization with specified username and password with given WebDatabase and HttpContext automagically! If succeeds returns true.
    /// </summary>
    public static bool Authorize(string username, string password, WebDatabase webDatabase, HttpContext httpContext)
    {
        WebDbUser? webDbUser = webDatabase.Users.FirstOrDefault(x => x.Username == username);
        if (webDbUser == null)
            return false;
        
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        byte[] passwordSalt = Convert.FromBase64String(webDbUser.PasswordSalt);

        byte[] createdHash = Rfc2898DeriveBytes.Pbkdf2(passwordBytes, passwordBytes, 600000, HashAlgorithmName.SHA256, 32);
        string createdHashAsString = Convert.ToBase64String(createdHash);

        if (webDbUser.PasswordHash != createdHashAsString)
            return false;

        httpContext.Response.Cookies.Append("NBLT-1", GenerateCookieForUserWithoutAuthentication(webDbUser.Id));
        
        return true;
    }
    /// <summary>
    /// Examines the current authentication cookie and, if it's correct, expands its expiry date by six months.
    /// </summary>
    public static void ExpandExpiryDateForAkaIntermediateValidation(WebDatabase webDatabase, HttpContext httpContext)
    {
        if (httpContext.Request.Cookies.TryGetValue("NBLT-1", out string? cookieValue))
        {
            if (!ParseAuthenticationCookie(cookieValue, out long userId, out DateTime expiryDate))
            {
                httpContext.Response.Cookies.Append("NBLT-1", "");
                return;
            }
            if (DateTime.Now > expiryDate || webDatabase.Users.Find(userId) == null)
            {
                httpContext.Response.Cookies.Append("NBLT-1", "");
                return;
            }

            httpContext.Response.Cookies.Append("NBLT-1", GenerateCookieForUserWithoutAuthentication(userId));
        }
    }
    /// <summary>
    /// Resets password for user. Doesn't call SaveChanges, so please do that.
    /// </summary>
    public static void ResetPasswordFor(WebDbUser user, string password)
    {
        user.PasswordHash = HashPasswordFor(password, out string newPasswordSalt);
        user.PasswordSalt = newPasswordSalt;
    }
    /// <summary>
    /// Hashes a password using PBKDF2. It's very slow on purpose
    /// </summary>
    public static string HashPasswordFor(string password, out string serializedPasswordSalt)
    {
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        byte[] passwordSalt = new byte[32];

        Random.Shared.NextBytes(passwordSalt);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(passwordBytes, passwordBytes, 600000, HashAlgorithmName.SHA256, 32);

        serializedPasswordSalt = Convert.ToBase64String(passwordSalt);
        return Convert.ToBase64String(hash);
    }

    /// <summary>
    /// Creates and serializes Server Provided Authorization data so that we save bandwidth or something. Essentially I just
    /// envision how JavaScript scripts running on people's browsers would have to ask server info about the current user too
    /// many times. So why not provide necessary info right in the HTML? Fewer API calls.
    /// </summary>
    /// <param name="webAuthentication">The WebAuthentication</param>
    /// <returns>Serialized JSON</returns>
    public static string SerializeSPADataSoThatWeSaveBandwidthOrSomething(WebAuthentication webAuthentication)
    {
        JsonObject returnedObject = new JsonObject()
        {
            ["UserId"] = webAuthentication.UserId,
            ["Username"] = webAuthentication.Username,
            ["IsGuest"] = webAuthentication.IsGuest
        };
        return returnedObject.ToJsonString();
    }

    [MemberNotNull(nameof(webAuthenticationCookieRsa))]
    private static void EnsureRSAExists()
    {
        if (webAuthenticationCookieRsa == null)
        {
            // here we initialize the RSA

            string? executablePath = AppContext.BaseDirectory;
            if (executablePath == null)
                WebFailure.FailImmediatelyDueToSetupProblem("AppContext.BaseDirectory's directory name is null, probably either running from root or in an unsupported envrionment");
            string cookieKeyPath = Path.Combine(executablePath, "security/cookieKey.pem");
            if (!File.Exists(cookieKeyPath))
                WebFailure.FailImmediatelyDueToSetupProblem("Private key for signing authentication cookies not found at security/cookieKey.pem");

            string pemContent = File.ReadAllText(cookieKeyPath);

            if (pemContent.Contains("Please note that this private key is deliberately not private to"))
            {
                // heuristics

                Trace.TraceWarning("Using default private key probably.");
                WebFailure.SetupWarning_DefaultCookiePrivateKey();
            }

            webAuthenticationCookieRsa = RSA.Create();
            webAuthenticationCookieRsa.ImportFromPem(pemContent.AsSpan());
        }
    }
}