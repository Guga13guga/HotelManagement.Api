using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Api.Core.Entitites;

[Table("RoomPictures", Schema = "Media")]
public class RoomPictures:BaseEntity
{
    [ForeignKey("Room")]
    public int RoomId { get; set; }

    [ForeignKey("Attachments")]
    public int AttachmentId { get; set; }

    public Room Room { get; set; }

    public Attachments Attachments { get; set; }

    public List<RoomPictures> Rooms { get; set; }
}
