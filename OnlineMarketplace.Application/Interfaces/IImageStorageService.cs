namespace OnlineMarketplace.Application.Interfaces;

public interface IImageStorageService
{
    Task<string> SaveImageAsync(
    string name,
    Stream stream,
    CancellationToken cancellationToken);
    public string? GetFilePath(string name);
    void DeleteImage(string name);
}
