namespace GymManagementSystemG02.Services.Interfaces
{
    // One place that knows how to store, read and remove files. Every module that needs uploads uses it.
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream stream, string originalFileName, string folder, CancellationToken ct = default);
        Task<bool> DeleteAsync(string fileName, string folder, CancellationToken ct = default);
        Task<(Stream Stream, string ContentType)?> GetFileAsync(string fileName, string folder, CancellationToken ct = default);
    }
}
