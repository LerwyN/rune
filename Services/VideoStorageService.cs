using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using RUNE.Database;

namespace RUNE.Services;

public sealed class VideoStorageService : IVideoStorageService
{
    private const long MaxVideoBytes = 100 * 1024 * 1024;
    private readonly IAmazonS3? _s3;
    private readonly string? _bucket;
    private readonly string? _endpoint;
    private readonly IWebHostEnvironment _environment;
    private readonly bool _usesSharedDatabase;

    public VideoStorageService(IConfiguration configuration, IWebHostEnvironment environment, IAmazonS3? s3 = null)
    {
        _environment = environment;
        _s3 = s3;
        _bucket = configuration["NeonStorage:Bucket"];
        _endpoint = configuration["AWS_ENDPOINT_URL_S3"]?.TrimEnd('/');
        _usesSharedDatabase = !DatabaseRegistration.UsesSqlite(configuration);
    }

    public async Task<string> StoreAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var contentType = extension switch
        {
            ".mp4" => "video/mp4",
            ".webm" => "video/webm",
            _ => throw new InvalidDataException("Yalnızca MP4 ve WEBM video dosyaları yüklenebilir.")
        };

        if (file.Length <= 0 || file.Length > MaxVideoBytes)
            throw new InvalidDataException("Video boş olamaz ve 100 MB sınırını aşamaz.");

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var key = $"game-videos/{fileName}";

        if (_s3 is not null && !string.IsNullOrWhiteSpace(_bucket))
        {
            await using var stream = file.OpenReadStream();
            await _s3.PutObjectAsync(new PutObjectRequest
            {
                BucketName = _bucket,
                Key = key,
                InputStream = stream,
                ContentType = contentType
            }, cancellationToken);

            if (!string.IsNullOrWhiteSpace(_endpoint))
                return $"{_endpoint}/{Uri.EscapeDataString(_bucket)}/{key}";

            throw new VideoStorageNotConfiguredException();
        }

        if (_usesSharedDatabase)
            throw new VideoStorageNotConfiguredException();

        if (!_environment.IsDevelopment())
            throw new VideoStorageNotConfiguredException();

        var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var directory = Path.Combine(webRoot, "videos", "uploads");
        Directory.CreateDirectory(directory);
        var destination = Path.Combine(directory, fileName);

        await using var input = file.OpenReadStream();
        await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await input.CopyToAsync(output, cancellationToken);
        return $"/videos/uploads/{fileName}";
    }
}
