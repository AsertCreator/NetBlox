using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NetBlox.Public.Web.Database;

[Keyless]
public class WebDbUserRelationship
{
    public long Id { get; set; }
    [ForeignKey(nameof(WebDbUser))]
    public long OtherId { get; set; }
    public UserRelationshipType RelationshipType { get; set; }
}