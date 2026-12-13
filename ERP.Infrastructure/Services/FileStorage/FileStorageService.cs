using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ERP.Infrastructure.Services.FileStorage;

public class FileStorageService : IFileStorageService
{
    private readonly FileStorageSettings _settings;
    private readonly ILogger<FileStorageService> _logger;
    private readonly string _basePath;

    public FileStorageService(IOptions<FileStorageSettings> settings, ILogger<FileStorageService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
        _basePath = Path.GetFullPath(_settings.BasePath);

        if (!Directory.Exists(_basePath))
            Directory.CreateDirectory(_basePath);
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var filePath = GetFilePath(fileName);
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        await using var fileStreamOutput = File.Create(filePath);
        await fileStream.CopyToAsync(fileStreamOutput, cancellationToken);

        _logger.LogInformation("File uploaded: {FilePath}", filePath);
        return GetRelativePath(filePath);
    }

    public async Task<Stream> DownloadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(filePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"File not found: {filePath}");

        var memoryStream = new MemoryStream();
        await using var fileStream = File.OpenRead(fullPath);
        await fileStream.CopyToAsync(memoryStream, cancellationToken);
        memoryStream.Position = 0;
        return memoryStream;
    }

    public Task DeleteAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(filePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("File deleted: {FilePath}", filePath);
        }
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(filePath);
        return Task.FromResult(File.Exists(fullPath));
    }

    public async Task<string> GetFileUrlAsync(string filePath, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult($"{_settings.BaseUrl}/{GetRelativePath(filePath)}");
    }

    public async Task<long> GetDirectorySizeAsync(string directoryPath, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(directoryPath);
        if (!Directory.Exists(fullPath)) return 0;

        var files = Directory.GetFiles(fullPath, "*", SearchOption.AllDirectories);
        return files.Sum(f => new FileInfo(f).Length);
    }

    public Task MoveAsync(string sourcePath, string destinationPath, CancellationToken cancellationToken = default)
    {
        var source = GetFullPath(sourcePath);
        var destination = GetFullPath(destinationPath);

        var destDir = Path.GetDirectoryName(destination);
        if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir))
            Directory.CreateDirectory(destDir);

        File.Move(source, destination);
        return Task.CompletedTask;
    }

    public Task CopyAsync(string sourcePath, string destinationPath, CancellationToken cancellationToken = default)
    {
        var source = GetFullPath(sourcePath);
        var destination = GetFullPath(destinationPath);

        var destDir = Path.GetDirectoryName(destination);
        if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir))
            Directory.CreateDirectory(destDir);

        File.Copy(source, destination);
        return Task.CompletedTask;
    }

    private string GetFilePath(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName)
            || Path.IsPathRooted(fileName)
            || fileName.IndexOfAny(new[] { '/', '\\' }) >= 0
            || fileName is "." or "..")
            throw new ArgumentException("A single file name is required.", nameof(fileName));

        var dateFolder = DateTime.UtcNow.ToString("yyyy/MM/dd");
        return GetFullPath(Path.Combine(dateFolder, fileName));
    }

    private string GetRelativePath(string fullPath)
    {
        var relativePath = Path.GetRelativePath(_basePath, fullPath);
        EnsurePathIsContained(relativePath);
        return relativePath;
    }

    private string GetFullPath(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || Path.IsPathRooted(relativePath))
            throw new ArgumentException("A relative file path is required.", nameof(relativePath));

        var fullPath = Path.GetFullPath(relativePath, _basePath);
        EnsurePathIsContained(Path.GetRelativePath(_basePath, fullPath));
        return fullPath;
    }

    private static void EnsurePathIsContained(string relativePath)
    {
        if (Path.IsPathRooted(relativePath)
            || relativePath == ".."
            || relativePath.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
            || relativePath.StartsWith($"..{Path.AltDirectorySeparatorChar}", StringComparison.Ordinal))
            throw new UnauthorizedAccessException("The requested path is outside the configured storage directory.");
    }
}

public class FileStorageSettings
{
    public string BasePath { get; set; } = "Uploads";
    public string BaseUrl { get; set; } = "/files";
    public long MaxFileSizeBytes { get; set; } = 104857600;
    public string[] AllowedExtensions { get; set; } = Array.Empty<string>();
}
