using OnlineMarketplace.Application.Helper;

namespace OnlineMarketplace.Application.Interfaces;

public interface IImageStorageService
{
    Task<string> SaveImageAsync(
        UploadKind kind,
        string name,
        Stream stream,
        CancellationToken cancellationToken);
    public string? GetFilePath(string name);
    void DeleteImage(string name);
}
