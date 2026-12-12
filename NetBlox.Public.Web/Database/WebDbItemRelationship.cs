using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NetBlox.Public.Web.Database;

[Keyless]
public class WebDbItemRelationship
{
    public long Id { get; set; }
    [ForeignKey(nameof(WebDbUser))]
    public long OwnerId { get; set; }
    public int Amount { get; set; }
}