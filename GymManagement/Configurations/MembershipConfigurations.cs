using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Configurations
{
    public class MembershipConfigurations : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(m =>m.Id);
            builder.Property(X => X.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            builder.HasOne(m => m.Plan)
               .WithMany(p => p.PlanSubscriptions)
               .HasForeignKey(m => m.PlanId)
               .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
