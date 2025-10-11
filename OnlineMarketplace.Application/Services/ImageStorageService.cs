using OnlineMarketplace.Application.Helper;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Helpers.Errors;
using Path = System.IO.Path;

namespace OnlineMarketplace.Application.Services;

public class ImageStorageService : IImageStorageService
{
    private readonly string _imageDirectory =
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
    private readonly HashSet<string> _safeExtensions =
        [".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp",];

    public async Task<string> SaveImageAsync(
        UploadKind kind,
        string name,
        Stream stream,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(stream);

        var extension = Path.GetExtension(name);
        if (!_safeExtensions.Contains(extension))
        {
            throw new FileExtensionNotAllowedException(extension);
        }

        string path;
        switch (kind)
        {
            case UploadKind.ProductImage:
                path = "images/Products";
                break;
            default:
                path = "Unknown";
                break;
        }

        var currentDirectory = Path.Combine(_imageDirectory, path);

        if (!Directory.Exists(currentDirectory))
        {
            Directory.CreateDirectory(currentDirectory);
        }

        var fileName = $"{path}/{Guid.NewGuid():N}{Path.GetExtension(name)}";
        var filePath = Path.Combine(_imageDirectory, fileName);

        await using var fileStream = File.Create(filePath);
        stream.Seek(0, SeekOrigin.Begin);
        await stream.CopyToAsync(fileStream, cancellationToken);
        return fileName;  
    }

    public string? GetFilePath(string name)
    {
        var filePath = Path.Combine(_imageDirectory, name);
        if (File.Exists(filePath))
        {
            return filePath;
        }

        return null;
    }

    public void DeleteImage(string name)
    {
        var filePath = Path.Combine(_imageDirectory, name);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
