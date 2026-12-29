using HotelManagement.Api.Core.Database;
using HotelManagement.Api.Core.Entitites;
using HotelManagement.Api.Domain.Dtos.Attachments;
using HotelManagement.Api.Domain.Interfaces;

namespace HotelManagement.Api.Domain.Services;

public class AttachmentService : IAttachmentService
{
    private readonly HotelDbContext _dbContext;

    public AttachmentService(HotelDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public AttachmentResponse GetAttachment(Guid FileId)
    {
        var fileExist = _dbContext.Attachments.FirstOrDefault(x => x.FileId == FileId);
        if (fileExist == null)
        {
            throw new Exception("File not found");
        }
        return new AttachmentResponse
        {
            FileName = fileExist.Name,
            ContentType = fileExist.ContentType,
            Content = fileExist.Content
        };
    }

    public Guid UploadAttachment(AttachmentsRequest request)
    {
        using var memoryStream = new MemoryStream();
        request.File.CopyTo(memoryStream);
        var attachment = new Attachments
        {
            FileId = Guid.NewGuid(),
            Name = request.File.FileName,
            ContentType = request.File.ContentType,
            Content = memoryStream.ToArray()
        };
        _dbContext.Attachments.Add(attachment);
        _dbContext.SaveChanges();
        return attachment.FileId;
    }
}
