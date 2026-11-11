using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace NetBlox.Public.Web.API;

// we obviously want to ommit password hash and salt from the response

public class UserResponseModel
{
    public long Id { get; set; }
    public string Username { get; set; } = "";
    public long CreatedTimestamp { get; set; } = 0;
    public long LastLoggedInTimestamp { get; set; } = 0;
}

[Route("api/v1/users")]
public class UsersAPIController : ControllerBase
{
    private readonly WebDatabase _context;
    
    public UsersAPIController(WebDatabase context)
    {
        _context = context;
    }

    [HttpGet("by-name/{name}")]
    public async Task<ActionResult<UserResponseModel>> GetByName(string name)
    {
        WebDbUser? webDbUser = await _context.Users.FirstOrDefaultAsync(x => x.Username == name);
        if (webDbUser == null)
            return NotFound("User not found");

        return Ok(ResponseFromDbUser(webDbUser));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseModel>> GetById(long id)
    {
        WebDbUser? webDbUser = await _context.Users.FindAsync(id);
        if (webDbUser == null)
            return NotFound("User not found");

        return Ok(ResponseFromDbUser(webDbUser));
    }

    [HttpGet("login")]
    public async Task<ActionResult> Login([FromQuery] string username, [FromQuery] string password)
    {
        WebDbUser? webDbUser = await _context.Users.FirstOrDefaultAsync(x => x.Username == username);
        if (webDbUser == null)
            return NotFound("User not found");
        if (WebAuthentication.Authorize(username, password, _context, HttpContext))
            return Ok();
        return Forbid();
    }

    [HttpGet("create")]
    public async Task<ActionResult> Create([FromQuery] string username, [FromQuery] string password)
    {
        WebDatabase.CreateUserError elaboration = default;
        WebDbUser? webDbUser = _context.TryCreateUser(username, password, ref elaboration);
        if (webDbUser == null)
        {
            return elaboration switch 
            {
                WebDatabase.CreateUserError.UsernameAlreadyTaken => StatusCode(403, "Username is already taken"),
                WebDatabase.CreateUserError.UsernameInvalid => StatusCode(403, "Username is invalid"),
                WebDatabase.CreateUserError.PasswordTooWeak => StatusCode(403, "Password is too weak"),
                _ or WebDatabase.CreateUserError.InternalFailure => StatusCode(403, "Internal failure"),
            };
        }

        Response.Cookies.Append("NBLT-1", WebAuthentication.GenerateCookieForUserWithoutAuthentication(webDbUser.Id));
        return Ok();
    }

    private UserResponseModel ResponseFromDbUser(WebDbUser webDbUser)
    {
        UserResponseModel responseModel = new UserResponseModel();
        responseModel.Id = webDbUser.Id;
        responseModel.Username = webDbUser.Username;
        responseModel.CreatedTimestamp = webDbUser.CreatedTimestamp;
        responseModel.LastLoggedInTimestamp = webDbUser.LastLoggedInTimestamp;

        return responseModel;
    }
}