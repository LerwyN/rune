using Microsoft.AspNetCore.Http;

namespace RUNE.Services;

public interface IVideoStorageService
{
    Task<string> StoreAsync(IFormFile file, CancellationToken cancellationToken = default);
}

public sealed class VideoStorageNotConfiguredException : InvalidOperationException
{
    public VideoStorageNotConfiguredException()
        : base("Paylaşılan veritabanında video kullanmak için yerel ve yayın ortamlarında aynı S3 uyumlu nesne deposu yapılandırılmalıdır.")
    {
    }
}
