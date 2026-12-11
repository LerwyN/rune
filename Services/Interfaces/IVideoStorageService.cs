using Microsoft.AspNetCore.Http;

namespace RUNE.Services;

public interface IVideoStorageService
{
    Task<string> StoreAsync(IFormFile file, CancellationToken cancellationToken = default);
}

public sealed class VideoStorageNotConfiguredException : InvalidOperationException
{
    public VideoStorageNotConfiguredException()
        : base("Video depolama alanı yapılandırılmamış. Geliştirme ortamında yerel depolama, yayın ortamında S3 uyumlu bucket ayarları gerekir.")
    {
    }
}
