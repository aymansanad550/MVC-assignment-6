namespace GymManagementSystemG02.Services.Classes
{
    using GymManagementSystemG02.Services.Interfaces;

    public class AttachmentService : IAttachmentService
    {
        private const long MaxSizeInBytes = 5 * 1024 * 1024;   // 5 MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

        private readonly IWebHostEnvironment _environment;

        public AttachmentService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string?> UploadAsync(Stream stream, string originalFileName, string folder, CancellationToken ct = default)
        {
            // 1) the stream itself
            if (stream is null || !stream.CanRead || stream.Length == 0)
                return null;

            // 2) the size
            if (stream.Length > MaxSizeInBytes)
                return null;

            // 3) the extension
            var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return null;

            // 4) a name nobody else can guess or overwrite
            var newFileName = $"{Guid.NewGuid()}{extension}";

            var directory = GetFolderPath(folder);
            Directory.CreateDirectory(directory);

            var fullPath = Path.Combine(directory, newFileName);
            await using var fileStream = new FileStream(fullPath, FileMode.CreateNew);
            await stream.CopyToAsync(fileStream, ct);

            return newFileName;
        }

        public Task<bool> DeleteAsync(string fileName, string folder, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folder))
                return Task.FromResult(false);

            // Path.GetFileName stops a name like ../../appsettings.json from escaping the folder
            var safeName = Path.GetFileName(fileName);
            var fullPath = Path.Combine(GetFolderPath(folder), safeName);

            if (!File.Exists(fullPath))
                return Task.FromResult(false);

            File.Delete(fullPath);
            return Task.FromResult(true);
        }

        public Task<(Stream Stream, string ContentType)?> GetFileAsync(string fileName, string folder, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folder))
                return Task.FromResult<(Stream, string ContentType)?>(null);

            var safeName = Path.GetFileName(fileName);
            var fullPath = Path.Combine(GetFolderPath(folder), safeName);

            if (!File.Exists(fullPath))
                return Task.FromResult<(Stream, string ContentType)?>(null);

            var contentType = Path.GetExtension(safeName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return Task.FromResult<(Stream, string ContentType)?>((stream, contentType));
        }

        // Files live outside wwwroot, so static files can't serve them; the controller streams them back.
        private string GetFolderPath(string folder)
            => Path.Combine(_environment.ContentRootPath, "Files", Path.GetFileName(folder));
    }
}
