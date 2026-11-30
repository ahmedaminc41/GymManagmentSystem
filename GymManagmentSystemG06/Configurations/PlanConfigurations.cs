using GymManagmentSystemG06.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystemG06.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(P => P.CreateAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(X =>
            {
                X.HasCheckConstraint("DurationDaysContraints", "DurationDays Between 1 And 365");
            });


        }
    }
}
