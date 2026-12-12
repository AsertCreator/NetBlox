namespace NetBlox.Public.Web.Database;

public class WebDbItemDescription
{
    public long Id { get; set; }
    public ItemType ItemType { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required Guid BlobFileId { get; set; }
}