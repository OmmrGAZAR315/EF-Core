using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(X => X.Phone)
               .HasColumnType("varchar")
               .HasMaxLength(11);
            builder.ComplexProperty(X => X.Address);

            builder.HasIndex(X => X.Email).IsUnique();
            builder.HasIndex(X => X.Phone).IsUnique();
            builder.ToTable(T =>
            {
                T.HasCheckConstraint($"{typeof(T).Name}_EmailCheck", "Email LIKE '_%@_%._%'");
                T.HasCheckConstraint($"{typeof(T).Name}_PhoneCheck", "LEN(Phone)=11 And(Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");
            });

        }
    }
}
