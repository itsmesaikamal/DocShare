namespace DocShare.Api.Services{
public class FileService : IFileService
{
    private readonly IWebHostEnvironment _env;

    public FileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> SaveFileAsync(
        IFormFile file)
    {
        string uploadsFolder =
            Path.Combine(
                _env.ContentRootPath,
                "Files");

        if (!Directory.Exists(
            uploadsFolder))
        {
            Directory.CreateDirectory(
                uploadsFolder);
        }

        string storedName =
            $"{Guid.NewGuid()}_{file.FileName}";

        string path =
            Path.Combine(
                uploadsFolder,
                storedName);

        using FileStream stream =
            new(path, FileMode.Create);

        await file.CopyToAsync(stream);

        return storedName;
    }
}
}