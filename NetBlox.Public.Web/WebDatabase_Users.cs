using System.Diagnostics;
using NetBlox.Public.Web.Database;
using NetBlox.Public.Web.Errors;

namespace NetBlox.Public.Web;

public partial class WebDatabase
{
    public WebDbUser? TryCreateUser(string username, string password, ref CreateUserError error)
    {
        try
        {
            username = username.TrimStart().TrimEnd();

            if (!WebValidation.ValidateUsername(username))
            {
                error = CreateUserError.UsernameInvalid;
                return null;
            }   
            if (!WebValidation.ValidatePassword(password))
            {
                error = CreateUserError.PasswordTooWeak;
                return null;
            }
            if (Users.Any(x => x.Username == username))
            {
                error = CreateUserError.UsernameAlreadyTaken;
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

            error = CreateUserError.None;

            return user;
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to create a new user: " + ex.GetType() + ", msg: " + ex.Message);
            error = CreateUserError.InternalFailure;
            return null;
        }
    }
    public bool TryMakeUserFollowUser(WebDbUser follower, WebDbUser followee, ref MakeUserFollowUserError error)
    {
        try
        {
            if (!Users.Contains(follower))
            {
                error = MakeUserFollowUserError.FollowerUserNotFound;
                return false;
            }
            if (!Users.Contains(followee))
            {
                error = MakeUserFollowUserError.FolloweeUserNotFound;
                return false;
            }

            if (follower.Id == followee.Id)
            {
                error = MakeUserFollowUserError.SelfFollowing;
                return false;
            }

            if (follower.UserStatus != WebDbUserStatus.Normal)
            {
                error = MakeUserFollowUserError.FollowerUserPunished;
                return false;
            }
            if (followee.UserStatus != WebDbUserStatus.Normal)
            {
                error = MakeUserFollowUserError.FolloweeUserPunished;
                return false;
            }

            WebDbUserRelationship? userRelationship =
                UserRelationships.FirstOrDefault(x => x.Id == follower.Id && x.OtherId == followee.Id && x.RelationshipType == UserRelationshipType.Follower);
            
            if (userRelationship != null) 
            {
                error = MakeUserFollowUserError.AlreadyFollowing;
                return false;
            }

            userRelationship = new WebDbUserRelationship();
            userRelationship.Id = follower.Id;
            userRelationship.OtherId = followee.Id;
            userRelationship.RelationshipType = UserRelationshipType.Follower;
            
            UserRelationships.Add(userRelationship);
            SaveChanges();

            error = MakeUserFollowUserError.None;
            return true;
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to make one user follow another one: " + ex.GetType() + ", msg: " + ex.Message);
            error = MakeUserFollowUserError.InternalFailure;
            return false;
        }
    }
    public bool TryMakeUserUnfollowUser(WebDbUser follower, long followeeId, ref MakeUserUnfollowUserError error)
    {
        try
        {
            if (!Users.Contains(follower))
            {
                error = MakeUserUnfollowUserError.FollowerUserNotFound;
                return false;
            }

            if (follower.UserStatus != WebDbUserStatus.Normal)
            {
                error = MakeUserUnfollowUserError.FollowerUserPunished;
                return false;
            }

            WebDbUserRelationship? userRelationship =
                UserRelationships.FirstOrDefault(x => x.Id == follower.Id && x.OtherId == followeeId && x.RelationshipType == UserRelationshipType.Follower);
            
            if (userRelationship == null) 
            {
                error = MakeUserUnfollowUserError.AlreadyNotFollowing;
                return false;
            }

            UserRelationships.Remove(userRelationship);
            SaveChanges();

            error = MakeUserUnfollowUserError.None;
            return true;
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to make one user unfollow another one: " + ex.GetType() + ", msg: " + ex.Message);
            error = MakeUserUnfollowUserError.InternalFailure;
            return false;
        }
    }
    public bool TryMakeUserBefriendUser(WebDbUser userA, WebDbUser userB, ref MakeUserBefriendUserError error)
    {
        try
        {
            if (!Users.Contains(userA))
            {
                error = MakeUserBefriendUserError.UserANotFound;
                return false;
            }
            if (!Users.Contains(userB))
            {
                error = MakeUserBefriendUserError.UserBNotFound;
                return false;
            }

            if (userA.Id == userB.Id)
            {
                error = MakeUserBefriendUserError.SelfBefriending;
                return false;
            }

            if (userA.UserStatus != WebDbUserStatus.Normal)
            {
                error = MakeUserBefriendUserError.UserAPunished;
                return false;
            }
            if (userB.UserStatus != WebDbUserStatus.Normal)
            {
                error = MakeUserBefriendUserError.UserBPunished;
                return false;
            }

            // yes if you're a friend of a person that person is friend of yours

            WebDbUserRelationship? userRelationship =
                UserRelationships.FirstOrDefault(
                    x => ((x.Id == userA.Id && x.OtherId == userB.Id) || (x.Id == userB.Id && x.OtherId == userA.Id)) &&
                    x.RelationshipType == UserRelationshipType.Friend);
            
            if (userRelationship != null) 
            {
                error = MakeUserBefriendUserError.AlreadyFriends;
                return false;
            }

            userRelationship = new WebDbUserRelationship();
            userRelationship.Id = userA.Id;
            userRelationship.OtherId = userB.Id;
            userRelationship.RelationshipType = UserRelationshipType.Friend;
            
            UserRelationships.Add(userRelationship);
            SaveChanges();

            error = MakeUserBefriendUserError.None;
            return true;
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to make one user befriend another one: " + ex.GetType() + ", msg: " + ex.Message);
            error = MakeUserBefriendUserError.InternalFailure;
            return false;
        }
    }
    public bool TryMakeUserUnfriendUser(WebDbUser userA, long notFriendAnymoreId, ref MakeUserUnfriendUserError error)
    {
        try
        {
            if (!Users.Contains(userA))
            {
                error = MakeUserUnfriendUserError.UnfrienderNotFound;
                return false;
            }

            if (userA.UserStatus != WebDbUserStatus.Normal)
            {
                error = MakeUserUnfriendUserError.UnfrienderPunished;
                return false;
            }

            WebDbUserRelationship? userRelationship =
                UserRelationships.FirstOrDefault(
                    x => ((x.Id == userA.Id && x.OtherId == notFriendAnymoreId) || (x.Id == notFriendAnymoreId && x.OtherId == userA.Id)) &&
                    x.RelationshipType == UserRelationshipType.Friend);
            
            if (userRelationship == null) 
            {
                error = MakeUserUnfriendUserError.AlreadyNotFriends;
                return false;
            }

            UserRelationships.Remove(userRelationship);
            SaveChanges();

            error = MakeUserUnfriendUserError.None;
            return true;
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to make one user unfriend another one: " + ex.GetType() + ", msg: " + ex.Message);
            error = MakeUserUnfriendUserError.InternalFailure;
            return false;
        }
    }
    public int TryGetUserFollowerCount(WebDbUser user, ref GetUserFollowerCountError error)
    {
        try
        {
            if (!Users.Contains(user))
            {
                error = GetUserFollowerCountError.UserNotFound;
                return -1;
            }

            if (user.UserStatus != WebDbUserStatus.Normal)
            {
                error = GetUserFollowerCountError.UserPunished;
                return -1;
            }

            error = GetUserFollowerCountError.None;
            return UserRelationships.Count(x => x.OtherId == user.Id && x.RelationshipType == UserRelationshipType.Follower);
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to count user followers: " + ex.GetType() + ", msg: " + ex.Message);
            error = GetUserFollowerCountError.InternalFailure;
            return -1;
        }
    }
    public int TryGetUserFriendCount(WebDbUser user, ref GetUserFriendCountError error)
    {
        try
        {
            if (!Users.Contains(user))
            {
                error = GetUserFriendCountError.UserNotFound;
                return -1;
            }

            if (user.UserStatus != WebDbUserStatus.Normal)
            {
                error = GetUserFriendCountError.UserPunished;
                return -1;
            }

            error = GetUserFriendCountError.None;
            return UserRelationships.Count(x => (x.OtherId == user.Id || x.Id == user.Id) && x.RelationshipType == UserRelationshipType.Friend);
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to count user friends: " + ex.GetType() + ", msg: " + ex.Message);
            error = GetUserFriendCountError.InternalFailure;
            return -1;
        }
    }
    public bool TrySetUserStatus(WebDbUser user, WebDbUserStatus status, ref SetUserStatusError error)
    {
        try
        {
            if (!Users.Contains(user))
            {
                error = SetUserStatusError.UserNotFound;
                return false;
            }
            if (user.UserStatus == status)
            {
                error = SetUserStatusError.UserStatusUnchanged;
                return false;
            }

            user.UserStatus = status;
            
            Users.Update(user);
            SaveChanges();

            error = SetUserStatusError.None;
            return true;
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to set user's status: " + ex.GetType() + ", msg: " + ex.Message);
            error = SetUserStatusError.InternalFailure;
            return false;
        }
    }

    public bool SafeDetermineIfUsersAreFriends(long userA, long userB)
    {
        try
        {
            return UserRelationships.Any(
                x => ((x.Id == userA && x.OtherId == userB) || (x.Id == userB && x.OtherId == userA)) &&
                x.RelationshipType == UserRelationshipType.Friend);
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to safely determine if people are friends: " + ex.GetType() + ", msg: " + ex.Message);
            return false;
        }
    }
    public bool SafeDetermineIfUserIsFollowingUser(long follower, long followee)
    {
        try
        {
            return UserRelationships.Any(
                x => x.Id == follower && x.OtherId == followee && x.RelationshipType == UserRelationshipType.Follower);
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to safely determine if people are friends: " + ex.GetType() + ", msg: " + ex.Message);
            return false;
        }
    }

    public string SafeGetUserBiography(WebDbUser user)
    {
        try
        {
            if (!Users.Contains(user))
                return "";
            if (user.UserStatus != WebDbUserStatus.Normal)
                return "";

            WebDbUserSecondary? secondary = user.UserSecondary;

            if (secondary == null)
                return "";

            return secondary.Biography;
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to safely get user's biography: " + ex.GetType() + ", msg: " + ex.Message);
            return "";
        }
    }

    public bool TrySetUserBiography(WebDbUser user, string biography, ref SetUserBiographyError error)
    {
        try
        {
            if (!Users.Contains(user))
            {
                error = SetUserBiographyError.UserNotFound;
                return false;
            }
            if (user.UserStatus != WebDbUserStatus.Normal)
            {
                error = SetUserBiographyError.UserPunished;
                return false;
            }

            WebDbUserSecondary? secondary = user.UserSecondary;

            if (secondary == null)
                secondary = AllocateUserSecondary(user);

            secondary.Biography = biography;
            
            UserSecondaries.Update(secondary);
            SaveChanges();

            error = SetUserBiographyError.None;
            return true;
        }
        catch (Exception ex)
        {
            Trace.TraceError("Error while trying to set user's biography: " + ex.GetType() + ", msg: " + ex.Message);
            error = SetUserBiographyError.InternalFailure;
            return false;
        }
    }

    /// <summary>
    /// Allocates a new user secondary for a user profile of a user. Doesn't save changes please do it yourself.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    private WebDbUserSecondary AllocateUserSecondary(WebDbUser user)
    {
        WebDbUserSecondary userSecondary = new WebDbUserSecondary();
        userSecondary.WebDbUserId = user.Id;

        UserSecondaries.Add(userSecondary);

        return userSecondary;
    }
}