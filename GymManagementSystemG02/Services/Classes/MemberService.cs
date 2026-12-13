using AutoMapper;
using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories.Classes;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Services.Classes
{
    public class MemberService : IMemberService
    {
        // Session 06 - Attachment Service: member photos are stored in Files/members,
        // and the Members table keeps only the file name.
        private const string PhotoFolder = "members";

        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository,
                             IMembershipRepository membershipRepository,
                             IAttachmentService attachmentService,
                             IMapper mapper)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdWithMembershipsAsync(id, ct);

            if (member is null)
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            // Business rule: the member must be at least 16 years old
            var minDateOfBirth = DateOnly.FromDateTime(DateTime.Today.AddYears(-16));
            if (model.DateOfBirth > minDateOfBirth)
                return false;

            // Business rule: email and phone must be unique
            if (await _memberRepository.IsEmailUsedAsync(model.Email, null, ct) ||
                await _memberRepository.IsPhoneUsedAsync(model.Phone, null, ct))
                return false;

            var member = _mapper.Map<Member>(model);
            member.CreatedAt = DateTime.Now;
            member.JoinDate = DateTime.Now;

            // The photo goes to disk first; the database only ever sees its new name
            if (model.PhotoFile is { Length: > 0 })
            {
                var photoName = await _attachmentService.UploadAsync(
                    model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, PhotoFolder, ct);

                if (photoName is null)
                    return false;   // rejected: not empty, not over 5 MB, .jpg/.jpeg/.png only

                member.Photo = photoName;
            }

            var saved = await _memberRepository.AddAsync(member, ct) > 0;

            // The row was not saved, so the file we just wrote must not stay on the disk
            if (!saved && member.Photo is not null)
                await _attachmentService.DeleteAsync(member.Photo, PhotoFolder, ct);

            return saved;
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct: ct);

            if (member is null)
                return null;

            return _mapper.Map<MemberToUpdateViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            // tracking: true, because this entity is about to be updated and saved
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, tracking: true, ct);

            if (member is null)
                return false;

            // Email and phone stay unique, ignoring this member's own values
            if (await _memberRepository.IsEmailUsedAsync(model.Email, id, ct) ||
                await _memberRepository.IsPhoneUsedAsync(model.Phone, id, ct))
                return false;

            string? uploadedPhoto = null;

            if (model.PhotoFile is { Length: > 0 })
            {
                uploadedPhoto = await _attachmentService.UploadAsync(
                    model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, PhotoFolder, ct);

                if (uploadedPhoto is null)
                    return false;
            }

            var oldPhoto = member.Photo;

            _mapper.Map(model, member);        // onto the existing entity: untouched fields are kept
            member.UpdatedAt = DateTime.Now;

            if (uploadedPhoto is not null)
                member.Photo = uploadedPhoto;

            var saved = await _memberRepository.UpdateAsync(member, ct) > 0;

            if (!saved)
            {
                // The database kept the old row, so remove the new file we just wrote
                if (uploadedPhoto is not null)
                    await _attachmentService.DeleteAsync(uploadedPhoto, PhotoFolder, ct);

                return false;
            }

            // The new photo is stored: the old file is no longer referenced by anything
            if (uploadedPhoto is not null && oldPhoto is not null)
                await _attachmentService.DeleteAsync(oldPhoto, PhotoFolder, ct);

            return true;
        }

        public async Task<MemberDetailsViewModel?> GetMemberToDeleteAsync(int id, CancellationToken ct = default)
            => await GetMemberDetailsAsync(id, ct);

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, tracking: true, ct);

            if (member is null)
                return false;

            // Business rule: a member with an active (or upcoming) membership can't be removed
            if (await _membershipRepository.AnyAsync(MS => MS.MemberId == id && MS.EndDate > DateTime.Now, ct))
                return false;

            var deleted = await _memberRepository.DeleteAsync(member, ct) > 0;

            // The row is gone, so its photo goes too
            if (deleted && member.Photo is not null)
                await _attachmentService.DeleteAsync(member.Photo, PhotoFolder, ct);

            return deleted;
        }

        // Session 06 - the Picture action streams the stored file back to the browser
        public Task<(Stream Stream, string ContentType)?> GetPhotoAsync(string fileName, CancellationToken ct = default)
            => _attachmentService.GetFileAsync(fileName, PhotoFolder, ct);
    }
}
