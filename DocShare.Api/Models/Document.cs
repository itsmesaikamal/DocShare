namespace DocShare.Api.Models{
public class Document
{
    public int Id { get; set; }

    public string FileName { get; set; }

    public string BlobName { get; set; }

    public Guid ShareId { get; set; }

    public DateTime ExpiryDate { get; set; }

    public DateTime CreatedDate { get; set; }

    public int UploadedBy { get; set; }
}
}