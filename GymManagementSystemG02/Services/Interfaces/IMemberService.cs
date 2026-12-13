using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberToDeleteAsync(int id, CancellationToken ct = default);
        Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default);

        // Session 06 - Attachment Service: read a stored member photo back for the Picture action
        Task<(Stream Stream, string ContentType)?> GetPhotoAsync(string fileName, CancellationToken ct = default);
    }
}
