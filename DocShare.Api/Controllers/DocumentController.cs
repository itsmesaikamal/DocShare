using DocShare.Api.Data;
using DocShare.Api.DTOs;
using DocShare.Api.Models;
using DocShare.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace DocShare.Api.Controllers{

[ApiController]
[Route("api/[controller]")]
public class DocumentController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IFileService _fileService;
    private readonly IWebHostEnvironment _environment;
    private readonly IBlobStorageService _blobService;

    public DocumentController(
        ApplicationDbContext context,
        IFileService fileService,
        IWebHostEnvironment environment,IBlobStorageService blobService)
    {
        _context = context;
        _fileService = fileService;
        _environment = environment;
        _blobService = blobService;
    }

    [Authorize]
    [HttpPost("upload")]
    public async Task<IActionResult> Upload(
        [FromForm] UploadDocumentDto dto)
    {
        if (dto.File == null || dto.File.Length == 0)
        {
            return BadRequest("No file uploaded");
        }

        //string storedFileName =
           // await _fileService.SaveFileAsync(dto.File);

           string blobName =
            await _blobService.UploadAsync(dto.File);

        Guid shareId = Guid.NewGuid();

        var document = new Document
        {
            FileName = dto.File.FileName,
            BlobName = blobName,
            ShareId = shareId,
            CreatedDate = DateTime.UtcNow,
            ExpiryDate = DateTime.UtcNow.AddHours(dto.ExpiryHours),
            UploadedBy = 1
        };

        _context.Documents.Add(document);

        await _context.SaveChangesAsync();

        string shareLink =
            $"{Request.Scheme}://{Request.Host}/api/document/download/{shareId}";

        return Ok(new
        {
            Message = "File uploaded successfully",
            ShareId = shareId,
            ShareLink = shareLink
        });
    }

[HttpGet("download/{shareId}")]
public async Task<IActionResult> Download(
    Guid shareId)
{
    var document =
        await _context.Documents
            .FirstOrDefaultAsync(
                x => x.ShareId == shareId);

    if (document == null)
    {
        return NotFound();
    }

    if (document.ExpiryDate <
        DateTime.UtcNow)
    {
        return BadRequest(
            "Link expired");
    }

    string sasUrl =
        _blobService.GenerateReadOnlySasUrl(
            document.BlobName);

    return Redirect(sasUrl);
}
   /*  [HttpGet("download/{shareId}")]
    public async Task<IActionResult> Download(Guid shareId)
    {
        var document =
            await _context.Documents
                .FirstOrDefaultAsync(x =>
                    x.ShareId == shareId);

        if (document == null)
        {
            return NotFound("Document not found");
        }

        if (document.ExpiryDate < DateTime.UtcNow)
        {
            return BadRequest("Link expired");
        }

        string filePath =
            Path.Combine(
                _environment.ContentRootPath,
                "Files",
                document.BlobName);

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound("File not found");
        }

        byte[] bytes =
            await System.IO.File.ReadAllBytesAsync(filePath);

        return File(
            bytes,
            "application/octet-stream",
            document.FileName);
    } */
}
}