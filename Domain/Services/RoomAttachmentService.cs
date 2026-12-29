using AutoMapper;
using HotelManagement.Api.Core.Database;
using HotelManagement.Api.Domain.Dtos.RoomAttachments;
using HotelManagement.Api.Domain.Interfaces;

namespace HotelManagement.Api.Domain.Services;

public class RoomAttachmentService : IRoomAttachmentService
{
    private readonly IMapper _map;
    private readonly HotelDbContext _db;

    public RoomAttachmentService(IMapper map, HotelDbContext db)
    {
        _map = map;
        _db = db;
    }

    public void AddRoomAttachment(RoomAttachmentDto roomAttachmentDto)
    {
        var roomAttachment = _map.Map<Core.Entitites.RoomPictures>(roomAttachmentDto);
        _db.RoomPictures.Add(roomAttachment);
        _db.SaveChanges();
    }  

    public List<RoomAttachmentDto> GetRoomAttachments(int roomId)
    {
        var roomAttachments = _db.RoomPictures.Where(r => r.RoomId == roomId).ToList();
        return _map.Map<List<RoomAttachmentDto>>(roomAttachments);
    }

    public void DeleteById(int attachmentId)
    {
        var roomAttachment = _db.RoomPictures.FirstOrDefault(r => r.AttachmentId == attachmentId);
        if (roomAttachment != null)
        {
            _db.RoomPictures.Remove(roomAttachment);
            _db.SaveChanges();
        }
    }

}
