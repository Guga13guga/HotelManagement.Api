using AutoMapper;
using HotelManagement.Api.Core.Database;
using HotelManagement.Api.Core.Entitites;
using HotelManagement.Api.Domain.Dtos.Room;
using HotelManagement.Api.Domain.Interfaces;

namespace HotelManagement.Api.Domain.Services;

public class RoomService : IRoomService
{
    private readonly IMapper _map;
    private readonly HotelDbContext _db;

    public RoomService(IMapper map, HotelDbContext db)
    {
        _map = map;
        _db = db;
    }

    public void AddNewRoom(RoomRequest request)
    {
      var dbRoom = _map.Map<Room>(request);
        _db.Rooms.Add(dbRoom);
        _db.SaveChanges();
    }

    public void DeleteById(int id)
    {
        var room = _db.Rooms.FirstOrDefault(r => r.Id == id);
        if (room != null)
        {
            _db.Rooms.Remove(room);
            _db.SaveChanges();
        }
        else
        {
            throw new Exception($"Room with ID {id} not found.");
        }
    }

    public List<RoomResponse> GetAllRooms()
    {
        var dbRooms = _db.Rooms.ToList();
        var response = _map.Map<List<RoomResponse>>(dbRooms);
        return response;
    }

    public void UpdateRoom(int id, RoomRequest request)
    {
        var existingRoom = _db.Rooms.FirstOrDefault(r => r.Id == id);
        if (existingRoom != null)
        {
            _map.Map(request, existingRoom);
            _db.SaveChanges();
        }
        else
        {
            throw new Exception($"Room with ID {id} not found.");
        }
    }
}
