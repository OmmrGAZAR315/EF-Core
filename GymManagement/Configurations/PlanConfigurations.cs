using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(X => X.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.ToTable(T =>
            {
                T.HasCheckConstraint("PlanDurationCheck", "DurationDays Between 1 and 365");
            });

            var seededAt = new DateTime(2026, 1, 1);
            builder.HasData(
                new Plan { Id = 1, Name = "Basic Plan",    Price = 300m,  DurationDays = 30,  IsActive = true,  CreatedAt = seededAt, Description = "Gym floor access during regular hours." },
                new Plan { Id = 2, Name = "Standard Plan", Price = 500m,  DurationDays = 60,  IsActive = false, CreatedAt = seededAt, Description = "Gym floor plus group classes." },
                new Plan { Id = 3, Name = "Premium Plan",  Price = 900m,  DurationDays = 90,  IsActive = true,  CreatedAt = seededAt, Description = "All classes, personal trainer sessions and locker." },
                new Plan { Id = 4, Name = "Annual Plan",   Price = 3000m, DurationDays = 365, IsActive = true,  CreatedAt = seededAt, Description = "Full access for a whole year at the best price." }
            );
        }
    }
}
