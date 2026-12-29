using AutoMapper;
using HotelManagement.Api.Core.Entitites;
using HotelManagement.Api.Domain.Dtos.Hotel;
using HotelManagement.Api.Domain.Dtos.Room;
using HotelManagement.Api.Domain.Dtos.RoomAttachments;

namespace HotelManagement.Api.Domain.Mappers;

public class HotelMapper:Profile
{
    public HotelMapper()
    {
        CreateMap<HotelRequest, Hotel>();
        CreateMap<Hotel, HotelResponse>();
        CreateMap<RoomRequest, Room>();
        CreateMap<Room, RoomResponse>();
        CreateMap<RoomAttachmentDto, RoomPictures>().ReverseMap();
    }
}
