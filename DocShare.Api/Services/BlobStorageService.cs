using Azure.Storage.Blobs;
using Azure.Storage.Sas;

namespace DocShare.Api.Services{

public class BlobStorageService
    : IBlobStorageService
{
    private readonly IConfiguration _configuration;

    public BlobStorageService(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<string> UploadAsync(
        IFormFile file)
    {
        string connectionString =
            _configuration["AzureStorage:ConnectionString"];

        string containerName =
            _configuration["AzureStorage:ContainerName"];

        BlobContainerClient container =
            new BlobContainerClient(
                connectionString,
                containerName);

        await container.CreateIfNotExistsAsync();

        string blobName =
            $"{Guid.NewGuid()}_{file.FileName}";

        BlobClient blob =
            container.GetBlobClient(blobName);

        using var stream =
            file.OpenReadStream();

        await blob.UploadAsync(
            stream,
            overwrite: true);

        return blobName;
    }

    public string GenerateReadOnlySasUrl(
        string blobName,
        int expiryMinutes = 15)
    {
        string connectionString =
            _configuration["AzureStorage:ConnectionString"];

        string containerName =
            _configuration["AzureStorage:ContainerName"];

        BlobContainerClient container =
            new BlobContainerClient(
                connectionString,
                containerName);

        BlobClient blob =
            container.GetBlobClient(blobName);

        BlobSasBuilder sas =
            new BlobSasBuilder
            {
                BlobContainerName =
                    containerName,

                BlobName =
                    blobName,

                Resource = "b",

                ExpiresOn =
                    DateTimeOffset.UtcNow
                        .AddMinutes(expiryMinutes)
            };

        sas.SetPermissions(
            BlobSasPermissions.Read);

        Uri sasUri =
            blob.GenerateSasUri(sas);

        return sasUri.ToString();
    }

    public async Task DeleteAsync(
        string blobName)
    {
        string connectionString =
            _configuration["AzureStorage:ConnectionString"];

        string containerName =
            _configuration["AzureStorage:ContainerName"];

        BlobContainerClient container =
            new BlobContainerClient(
                connectionString,
                containerName);

        BlobClient blob =
            container.GetBlobClient(blobName);

        await blob.DeleteIfExistsAsync();
    }
}
}