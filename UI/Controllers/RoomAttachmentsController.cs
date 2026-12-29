using HotelManagement.Api.Domain.Dtos.RoomAttachments;
using HotelManagement.Api.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Api.UI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoomAttachmentsController : ControllerBase
{
    private readonly IRoomAttachmentService _roomAttachmentService;

    public RoomAttachmentsController(IRoomAttachmentService roomAttachmentService)
    {
        _roomAttachmentService = roomAttachmentService;
    }

    [HttpGet("{roomId}")]
    public IActionResult GetRoomAttachments(int roomId)
    {
        var roomAttachments = _roomAttachmentService.GetRoomAttachments(roomId);
        return Ok(roomAttachments);
    }

    [HttpPost]
    public IActionResult AddRoomAttachment([FromBody] RoomAttachmentDto roomAttachmentDto)
    {
        _roomAttachmentService.AddRoomAttachment(roomAttachmentDto);
        return Ok();
    }

    [HttpDelete("{attachmentId}")]
    public IActionResult DeleteRoomAttachment(int attachmentId)
    {
        _roomAttachmentService.DeleteById(attachmentId);
        return Ok();
    }

}
