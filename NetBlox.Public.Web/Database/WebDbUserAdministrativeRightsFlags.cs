namespace NetBlox.Public.Web.Database;

[Flags]
public enum WebDbUserAdministrativeRightsFlags
{
    RegularUser = 0, ContentModerator = 1, SystemAdministrator = 2
}