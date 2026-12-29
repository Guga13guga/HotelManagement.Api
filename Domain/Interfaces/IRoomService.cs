using HotelManagement.Api.Domain.Dtos.Room;

namespace HotelManagement.Api.Domain.Interfaces;

public interface IRoomService
{
    void AddNewRoom(RoomRequest request);

    List<RoomResponse> GetAllRooms();

    void UpdateRoom(int id, RoomRequest request);

    void DeleteById(int id);

}
