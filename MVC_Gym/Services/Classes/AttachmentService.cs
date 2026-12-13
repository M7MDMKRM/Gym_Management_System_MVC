using MVC_Gym.Services.Interfaces;

namespace MVC_Gym.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png"
        };

        private readonly IWebHostEnvironment _env;

        public AttachmentService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return null;

            var extension = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
                return null;

            if (fileStream.CanSeek && fileStream.Length > MaxFileSizeBytes)
                return null;

            var folderPath = Path.Combine(_env.WebRootPath, "Files", folderName);
            Directory.CreateDirectory(folderPath);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folderPath, uniqueFileName);

            await using var destinationStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            await fileStream.CopyToAsync(destinationStream, ct);

            return uniqueFileName;
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return false;

            var filePath = Path.Combine(_env.WebRootPath, "Files", folderName, Path.GetFileName(fileName));
            if (!File.Exists(filePath))
                return false;

            File.Delete(filePath);
            return true;
        }

        public (Stream FileStream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return null;

            var filePath = Path.Combine(_env.WebRootPath, "Files", folderName, Path.GetFileName(fileName));
            if (!File.Exists(filePath))
                return null;

            var contentType = Path.GetExtension(filePath).ToLowerInvariant() switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, contentType);
        }
    }
}
