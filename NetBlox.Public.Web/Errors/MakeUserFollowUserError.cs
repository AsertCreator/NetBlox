namespace NetBlox.Public.Web.Errors;

public enum MakeUserFollowUserError
{
    None, SelfFollowing, FollowerUserNotFound, FolloweeUserNotFound, FollowerUserPunished, FolloweeUserPunished, AlreadyFollowing, InternalFailure
}