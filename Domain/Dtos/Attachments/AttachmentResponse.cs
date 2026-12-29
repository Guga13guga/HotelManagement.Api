namespace HotelManagement.Api.Domain.Dtos.Attachments;

public class AttachmentResponse
{
    public string FileName { get; set; }

    public string ContentType { get; set; }

    public byte[] Content{ get; set; }
}
