using HotelManagement.Api.Domain.Dtos.Hotel;
using HotelManagement.Api.Domain.Dtos.Room;
using HotelManagement.Api.Domain.Interfaces;
using HotelManagement.Api.Domain.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Api.UI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoomController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpPost]
    public IActionResult AddNewRoom([FromBody] RoomRequest request)
    {
        _roomService.AddNewRoom(request);
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, [FromBody] RoomRequest request)
    {
        _roomService.UpdateRoom(id, request);
        return Ok();
    }

    [HttpGet]
    public IActionResult GetAllRooms()
    {
        var rooms = _roomService.GetAllRooms();
        return Ok(rooms);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        _roomService.DeleteById(id);
        return Ok();
    }
}
