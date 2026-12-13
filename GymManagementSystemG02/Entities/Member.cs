namespace GymManagementSystemG02.Entities
{
    public class Member : GymUser
    {
        public DateTime JoinDate { get; set; }

        // Session 06 - Attachment Service: only the file name is stored here.
        // The bytes live on disk in Files/members (see IAttachmentService).
        public string? Photo { get; set; }

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
