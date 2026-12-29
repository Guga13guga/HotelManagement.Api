using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Api.Domain.Dtos.RoomAttachments;

public class RoomAttachmentDto
{
    public int RoomId { get; set; }
    public int AttachmentId { get; set; }
}
