using System;

namespace SalamTech.BLL.Extensions
{
    public static class ImagePathHelper
    {
        public const string BlobImagesBaseUrl = "https://salamtak.blob.core.windows.net/images/";

        public static string ToBlobImageUrl(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return imagePath;

            var normalized = imagePath.Trim();

            var lastHttpsIndex = normalized.LastIndexOf("https://", StringComparison.OrdinalIgnoreCase);
            var lastHttpIndex = normalized.LastIndexOf("http://", StringComparison.OrdinalIgnoreCase);
            var nestedUrlIndex = Math.Max(lastHttpsIndex, lastHttpIndex);
            if (nestedUrlIndex > 0)
            {
                normalized = normalized.Substring(nestedUrlIndex);
            }

            if (Uri.TryCreate(normalized, UriKind.Absolute, out var absoluteUri))
            {
                var absolutePath = absoluteUri.AbsolutePath?.Replace('\\', '/');
                if (string.IsNullOrWhiteSpace(absolutePath))
                    return normalized;

                if (absolutePath.IndexOf("/images/", StringComparison.OrdinalIgnoreCase) < 0 &&
                    absolutePath.IndexOf("/wwwroot/", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    return normalized;
                }

                normalized = absolutePath;
            }

            normalized = normalized.Replace('\\', '/').TrimStart('/');

            if (normalized.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase))
                normalized = normalized.Substring("wwwroot/".Length);

            if (normalized.StartsWith("images/", StringComparison.OrdinalIgnoreCase))
                normalized = normalized.Substring("images/".Length);

            if (string.IsNullOrWhiteSpace(normalized))
                return string.Empty;

            return BlobImagesBaseUrl + normalized;
        }
    }
}
