using HotelManagement.Api.Domain.Dtos.Attachments;
using HotelManagement.Api.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Api.UI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AttachmentController : ControllerBase
{
    private readonly IAttachmentService _attachService;

    public AttachmentController(IAttachmentService attachService)
    {
        _attachService = attachService;
    }

    [HttpGet]
    public IActionResult GetAttachment(Guid fileId)
    {
        var attachment = _attachService.GetAttachment(fileId);
        return File(attachment.Content, attachment.ContentType, attachment.FileName);
    }

    [HttpPost]
    public IActionResult UploadAttachment([FromForm] AttachmentsRequest request)
    {
        var id = _attachService.UploadAttachment(request);
        return Ok(id);
    }
}
