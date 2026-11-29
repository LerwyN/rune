using Microsoft.AspNetCore.Http;

namespace RUNE.Services;

public interface IImageStorageService
{
    Task<string> StoreAsync(IFormFile file, CancellationToken cancellationToken = default);
}

public sealed class ImageStorageNotConfiguredException : InvalidOperationException
{
    public ImageStorageNotConfiguredException()
        : base("Neon Object Storage yapılandırılmamış. Görsel yüklemek için Render ortamına Neon bucket ayarlarını ekleyin.")
    {
    }
}



