using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetBlox.Public.Web.Database;
using NetBlox.Public.Web.Errors;

namespace NetBlox.Public.Web.API;

// we obviously want to ommit password hash and salt from the response

public class UserResponseModel
{
    public long Id { get; set; }
    public string Username { get; set; } = "";
    public long CreatedTimestamp { get; set; } = 0;
    public long LastLoggedInTimestamp { get; set; } = 0;
    public long FollowerCount { get; set; } = 0;
    public long FriendCount { get; set; } = 0;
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
        HttpContext.Response.ContentType = "text/plain";

        WebDbUser? webDbUser = await _context.Users.FirstOrDefaultAsync(x => x.Username == name);
        if (webDbUser == null)
            return NotFound("User not found");

        return Ok(ResponseFromDbUser(webDbUser));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseModel>> GetById(long id)
    {
        HttpContext.Response.ContentType = "text/plain";

        WebDbUser? webDbUser = await _context.Users.FindAsync(id);
        if (webDbUser == null)
            return NotFound("User not found");

        return Ok(ResponseFromDbUser(webDbUser));
    }

    [HttpGet("login")]
    public async Task<ActionResult> Login([FromQuery] string? username, [FromQuery] string? password)
    {
        HttpContext.Response.ContentType = "text/plain";

        if (username == null || password == null)
            return BadRequest();

        WebDbUser? webDbUser = await _context.Users.FirstOrDefaultAsync(x => x.Username == username);
        if (webDbUser == null)
            return NotFound("User not found");
        if (WebAuthentication.Authorize(username, password, _context, HttpContext))
            return Ok();
        return Forbid();
    }

    [HttpGet("create")]
    public async Task<ActionResult> Create([FromQuery] string? username, [FromQuery] string? password)
    {
        HttpContext.Response.ContentType = "text/plain";

        if (username == null || password == null)
            return BadRequest();

        CreateUserError elaboration = default;
        WebDbUser? webDbUser = _context.TryCreateUser(username, password, ref elaboration);
        if (webDbUser == null)
        {
            return elaboration switch 
            {
                CreateUserError.UsernameAlreadyTaken => StatusCode(403, "Username is already taken"),
                CreateUserError.UsernameInvalid => StatusCode(403, "Username is invalid"),
                CreateUserError.PasswordTooWeak => StatusCode(403, "Password is too weak"),
                _ or CreateUserError.InternalFailure => StatusCode(500, "Internal failure"),
            };
        }

        Response.Cookies.Append("NBLT-1", WebAuthentication.GenerateCookieForUserWithoutAuthentication(webDbUser.Id));
        return Ok();
    }

    [HttpGet("friend")]
    public async Task<ActionResult> Befriend([FromQuery] long? targetUser)
    {
        HttpContext.Response.ContentType = "text/plain";

        if (!targetUser.HasValue)
            return BadRequest();

        WebAuthentication? webAuth = WebAuthentication.GetForRequest(_context, HttpContext.Request);
        WebDbUser? actor = _context.Users.Find(webAuth.UserId);

        if (webAuth == null || webAuth.IsGuest || actor == null)
            return Unauthorized("You must be logged into an account first");

        WebDbUser? user = _context.Users.FirstOrDefault(x => x.Id == targetUser.Value);
        if (user == null)
            return StatusCode(403, "Cannot befriend a non-existent user");
        
        MakeUserBefriendUserError elaboration = default;
        if (!_context.TryMakeUserBefriendUser(actor, user, ref elaboration))
        {
            return elaboration switch
            {
                MakeUserBefriendUserError.UserANotFound => StatusCode(403, "Befriender is not found"),
                MakeUserBefriendUserError.UserAPunished => StatusCode(403, "Befriender cannot do this action"),
                MakeUserBefriendUserError.UserBNotFound => StatusCode(403, "New friend is not found"),
                MakeUserBefriendUserError.UserBPunished => StatusCode(403, "New friend is not friendable"),
                MakeUserBefriendUserError.AlreadyFriends => StatusCode(403, "Befriender and the friend are already friends"),
                _ or MakeUserBefriendUserError.InternalFailure => StatusCode(500, "Internal failure"),
            };
        }
        
        return Ok();
    }

    [HttpDelete("friend")]
    public async Task<ActionResult> Unfriend([FromQuery] long? targetUser)
    {
        HttpContext.Response.ContentType = "text/plain";

        if (!targetUser.HasValue)
            return BadRequest();

        WebAuthentication? webAuth = WebAuthentication.GetForRequest(_context, HttpContext.Request);
        WebDbUser? actor = _context.Users.Find(webAuth.UserId);
        
        if (webAuth == null || webAuth.IsGuest || actor == null)
            return Unauthorized("You must be logged into an account first");
        
        MakeUserUnfriendUserError elaboration = default;
        if (!_context.TryMakeUserUnfriendUser(actor, targetUser.Value, ref elaboration))
        {
            return elaboration switch
            {
                MakeUserUnfriendUserError.UnfrienderNotFound => StatusCode(403, "Unfriender is not found"),
                MakeUserUnfriendUserError.UnfrienderPunished => StatusCode(403, "Unfriender cannot do this action"),
                MakeUserUnfriendUserError.AlreadyNotFriends => StatusCode(403, "Unfriender and the person are already not friends"),
                _ or MakeUserUnfriendUserError.InternalFailure => StatusCode(500, "Internal failure"),
            };
        }
        
        return Ok();
    }


    [HttpGet("follow")]
    public async Task<ActionResult> Follow([FromQuery] long? targetUser)
    {
        HttpContext.Response.ContentType = "text/plain";

        if (!targetUser.HasValue)
            return BadRequest();

        WebAuthentication? webAuth = WebAuthentication.GetForRequest(_context, HttpContext.Request);
        WebDbUser? actor = _context.Users.Find(webAuth.UserId);
        
        if (webAuth == null || webAuth.IsGuest || actor == null)
            return Unauthorized("You must be logged into an account first");

        WebDbUser? user = _context.Users.FirstOrDefault(x => x.Id == targetUser.Value);
        if (user == null)
            return StatusCode(403, "Cannot follow a non-existent user");
        
        MakeUserFollowUserError elaboration = default;
        if (!_context.TryMakeUserFollowUser(actor, user, ref elaboration))
        {
            return elaboration switch
            {
                MakeUserFollowUserError.FolloweeUserNotFound => StatusCode(403, "Followee is not found"),
                MakeUserFollowUserError.FolloweeUserPunished => StatusCode(403, "Followee cannot be followed"),
                MakeUserFollowUserError.FollowerUserNotFound => StatusCode(403, "Follower is be found"),
                MakeUserFollowUserError.FollowerUserPunished => StatusCode(403, "Follower cannot do this action"),
                MakeUserFollowUserError.AlreadyFollowing => StatusCode(403, "Follower is already following the followee"),
                _ or MakeUserFollowUserError.InternalFailure => StatusCode(500, "Internal failure"),
            };
        }
        
        return Ok();
    }

    [HttpDelete("follow")]
    public async Task<ActionResult> Unfollow([FromQuery] long? targetUser)
    {
        HttpContext.Response.ContentType = "text/plain";

        if (!targetUser.HasValue)
            return BadRequest();

        WebAuthentication? webAuth = WebAuthentication.GetForRequest(_context, HttpContext.Request);
        WebDbUser? actor = _context.Users.Find(webAuth.UserId);

        if (webAuth == null || webAuth.IsGuest || actor == null)
            return Unauthorized("You must be logged into an account first");
        
        MakeUserUnfollowUserError elaboration = default;
        if (!_context.TryMakeUserUnfollowUser(actor, targetUser.Value, ref elaboration))
        {
            return elaboration switch
            {
                MakeUserUnfollowUserError.FollowerUserNotFound => StatusCode(403, "Follower is not found"),
                MakeUserUnfollowUserError.FollowerUserPunished => StatusCode(403, "Follower cannot do this action"),
                MakeUserUnfollowUserError.AlreadyNotFollowing => StatusCode(403, "Follower is already not following the person"),
                _ or MakeUserUnfollowUserError.InternalFailure => StatusCode(500, "Internal failure"),
            };
        }
        
        return Ok();
    }

    private UserResponseModel ResponseFromDbUser(WebDbUser webDbUser)
    {
        UserResponseModel responseModel = new UserResponseModel();
        responseModel.Id = webDbUser.Id;
        responseModel.Username = webDbUser.Username;
        responseModel.CreatedTimestamp = webDbUser.CreatedTimestamp;
        responseModel.LastLoggedInTimestamp = webDbUser.LastLoggedInTimestamp;

        GetUserFollowerCountError followerCountError = GetUserFollowerCountError.None;
        responseModel.FollowerCount = _context.TryGetUserFollowerCount(webDbUser, ref followerCountError);

        GetUserFriendCountError friendCountError = GetUserFriendCountError.None;
        responseModel.FriendCount = _context.TryGetUserFriendCount(webDbUser, ref friendCountError);

        return responseModel;
    }
}