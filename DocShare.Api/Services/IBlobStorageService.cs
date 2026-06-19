namespace DocShare.Api.Services{

public interface IBlobStorageService
{
    Task<string> UploadAsync(IFormFile file);

    string GenerateReadOnlySasUrl(
        string blobName,
        int expiryMinutes = 15);

    Task DeleteAsync(string blobName);
}
}