using System;
using System.IO;
using System.Linq;

namespace KooliProjekt.Application.Features.Cars
{
    public static class FileValidationRules
    {
        public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        // Faili nimi ei tohi sisaldada kaustu (nt ..\..\web.config)
        public static bool IsSafeFileName(string fileName)
        {
            return !string.IsNullOrWhiteSpace(fileName) &&
                   Path.GetFileName(fileName) == fileName &&
                   fileName.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
        }

        public static bool HasAllowedExtension(string fileName)
        {
            var extension = Path.GetExtension(fileName ?? "").ToLower();
            return AllowedExtensions.Contains(extension);
        }
    }
}
