namespace DocShare.Api.DTOs{

public class UploadDocumentDto
{
    public IFormFile File { get; set; }

    public int ExpiryHours { get; set; }
}
}