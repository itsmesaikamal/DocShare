namespace DocShare.Api.Services{
public interface IFileService
{
    Task<string> SaveFileAsync(IFormFile file);
}
}