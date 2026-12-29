using HotelManagement.Api.Domain.Dtos.RoomAttachments;

namespace HotelManagement.Api.Domain.Interfaces;

public interface IRoomAttachmentService
{
    void AddRoomAttachment(RoomAttachmentDto roomAttachmentDto);
    List<RoomAttachmentDto> GetRoomAttachments(int roomId);

    void DeleteById(int attachmentId);
}
