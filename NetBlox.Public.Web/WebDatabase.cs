using Microsoft.EntityFrameworkCore;
using NetBlox.Public.Web.Database;

namespace NetBlox.Public.Web;

public partial class WebDatabase : DbContext
{
    public DbSet<WebDbUser> Users { get; set; }
    public DbSet<WebDbUserRelationship> UserRelationships { get; set; }
    public DbSet<WebDbItemDescription> ItemDescriptions { get; set; }
    public DbSet<WebDbItemRelationship> ItemRelationships { get; set; }
    public DbSet<WebDbUserSecondary> UserSecondaries { get; set; }

    public WebDatabase(DbContextOptions<WebDatabase> options) : base(options) { }
}