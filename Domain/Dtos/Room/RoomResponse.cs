using HotelManagement.Api.Core.Entitites;

namespace HotelManagement.Api.Domain.Dtos.Room;

public class RoomResponse
{
    public int Id { get; set; }
    public required string Number { get; set; }

    public int Floor { get; set; }

    public required RoomType RoomType { get; set; }

    public bool IsOcupated { get; set; }

    public decimal Price { get; set; }

}
