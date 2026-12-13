using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystemG02.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(P => P.Name).HasColumnType("varchar(50)");
            builder.Property(P => P.Description).HasColumnType("varchar(200)");
            builder.Property(P => P.Price).HasColumnType("decimal(10,2)");
            builder.Property(P => P.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.ToTable(X =>
            {
                X.HasCheckConstraint("ck_DurationDaysConstraint", "DurationDays Between 1 And 365");
            });
        }
    }
}
