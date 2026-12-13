using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystemG02.Configurations
{
    public class MemberConfigurations : GymUserConfigurations<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);
            builder.Property(M => M.JoinDate).HasDefaultValueSql("GETDATE()");

            // Session 06: the photo file name only, never the bytes
            builder.Property(M => M.Photo).HasColumnType("varchar(200)");
        }
    }
}
