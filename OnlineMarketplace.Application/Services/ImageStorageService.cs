using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;

public class ImageStorageService : IImageStorageService
{
    private readonly string _imageDirectory =
        System.IO.Path.Combine(Directory.GetCurrentDirectory(), "/wwwroot/images");
    private readonly HashSet<string> _safeExtensions =
        [".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp",];

    public async Task<string> SaveImageAsync(
        string name,
        Stream stream,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(stream);

        var extension = System.IO.Path.GetExtension(name);
        if (!_safeExtensions.Contains(extension))
        {
            throw new FileExtensionNotAllowedException(extension);
        }

        if (!Directory.Exists(_imageDirectory))
        {
            Directory.CreateDirectory(_imageDirectory);
        }

        var fileName = $"{Guid.NewGuid():N}{System.IO.Path.GetExtension(name)}";
        var filePath = System.IO.Path.Combine(_imageDirectory, fileName);

        await using var fileStream = File.Create(filePath);
        stream.Seek(0, SeekOrigin.Begin);
        await stream.CopyToAsync(fileStream, cancellationToken);

        return fileName;
    }

    public string? GetFilePath(string name)
    {
        var filePath = System.IO.Path.Combine(_imageDirectory, name);
        if (File.Exists(filePath))
        {
            return filePath;
        }

        return null;
    }

    public void DeleteImage(string name)
    {
        var filePath = System.IO.Path.Combine(_imageDirectory, name);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
