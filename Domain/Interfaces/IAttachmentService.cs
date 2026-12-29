using HotelManagement.Api.Domain.Dtos.Attachments;

namespace HotelManagement.Api.Domain.Interfaces;

public interface IAttachmentService
{
    Guid UploadAttachment(AttachmentsRequest request);
    AttachmentResponse GetAttachment(Guid fileId);
}
