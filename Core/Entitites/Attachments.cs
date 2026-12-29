using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Api.Core.Entitites;

[Table("Attachments", Schema = "Media")]
public class Attachments : BaseEntity
{
    public string? Name { get; set; }

    public string? ContentType { get; set; }

    public byte[]? Content { get; set; }

    public Guid FileId { get; set; }
}
