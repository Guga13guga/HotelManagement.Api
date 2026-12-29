using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Api.Core.Entitites;

[Table("Rooms", Schema = "Main")]
public class Room:BaseEntity
{
    public required string Number { get; set; }

    public int Floor { get; set; }

    public required RoomType RoomType { get; set; }

    public bool IsOcupated { get; set; } = false;

    public decimal Price { get; set; }

    public List<RoomPictures> Pictures { get; set; }
}
