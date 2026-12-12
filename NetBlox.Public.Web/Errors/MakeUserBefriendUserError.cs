namespace NetBlox.Public.Web.Errors;

public enum MakeUserBefriendUserError
{
    None, SelfBefriending, UserANotFound, UserBNotFound, UserAPunished, UserBPunished, AlreadyFriends, InternalFailure
}