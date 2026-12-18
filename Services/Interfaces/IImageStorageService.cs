using Microsoft.AspNetCore.Http;

namespace RUNE.Services;

public interface IImageStorageService
{
    Task<string> StoreAsync(IFormFile file, CancellationToken cancellationToken = default);
}

public sealed class ImageStorageNotConfiguredException : InvalidOperationException
{
    public ImageStorageNotConfiguredException()
        : base("Görsel yüklemek için yerel ve yayın ortamlarında aynı S3 uyumlu nesne deposu yapılandırılmalıdır.")
    {
    }
}



