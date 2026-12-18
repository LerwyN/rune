using Microsoft.AspNetCore.Http;
using RUNE.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Amazon.S3;
using Amazon.S3.Model;
using RUNE.Database;

namespace RUNE.Services;

public sealed class ImageStorageService : IImageStorageService
{
    private const long MaxImageBytes = 10 * 1024 * 1024;
    private readonly IAmazonS3? _s3;
    private readonly string? _bucket;
    private readonly string? _endpoint;
    private readonly IWebHostEnvironment _environment;
    private readonly bool _usesSharedDatabase;

    public ImageStorageService(
        IConfiguration configuration,
        IWebHostEnvironment environment,
        IAmazonS3? s3 = null)
    {
        _environment = environment;
        _s3 = s3;
        _bucket = configuration["NeonStorage:Bucket"];
        _endpoint = configuration["AWS_ENDPOINT_URL_S3"]?.TrimEnd('/');
        _usesSharedDatabase = !DatabaseRegistration.UsesSqlite(configuration);
    }

    public async Task<string> StoreAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        var (extension, contentType) = await ValidateImageAsync(file, cancellationToken);
        var key = $"games/{Guid.NewGuid():N}{extension}";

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

            if (string.IsNullOrWhiteSpace(_endpoint))
            {
                throw new ImageStorageNotConfiguredException();
            }

            return $"{_endpoint}/{Uri.EscapeDataString(_bucket)}/{key}";
        }

        // Render yerel disk yoluna erişemez. Yalnızca bu bilgisayarda bulunan
        // bir dosyaya ortak veritabanından başvuru kaydetmek yerine açık hata ver.
        if (_usesSharedDatabase)
            throw new ImageStorageNotConfiguredException();

        if (!_environment.IsDevelopment())
        {
            throw new ImageStorageNotConfiguredException();
        }

        var webRoot = _environment.WebRootPath
            ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var relativePath = Path.Combine("uploads", "games", key["games/".Length..])
            .Replace(Path.DirectorySeparatorChar, '/');
        var destination = Path.Combine(webRoot, "uploads", "games", Path.GetFileName(key));
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);

        await using (var input = file.OpenReadStream())
        await using (var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await input.CopyToAsync(output, cancellationToken);
        }

        return $"/{relativePath}";
    }

    private static async Task<(string Extension, string ContentType)> ValidateImageAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file.Length <= 0 || file.Length > MaxImageBytes)
        {
            throw new InvalidDataException("Görsel boş olamaz ve 10 MB sınırını aşamaz.");
        }

        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var bytesRead = await stream.ReadAsync(header, cancellationToken);

        if (bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
        {
            return (".jpg", "image/jpeg");
        }

        if (bytesRead >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
        {
            return (".png", "image/png");
        }

        if (bytesRead >= 12
            && header.AsSpan(0, 4).SequenceEqual("RIFF"u8)
            && header.AsSpan(8, 4).SequenceEqual("WEBP"u8))
        {
            return (".webp", "image/webp");
        }

        throw new InvalidDataException("Yalnızca geçerli JPG, PNG veya WEBP görselleri yüklenebilir.");
    }
}



