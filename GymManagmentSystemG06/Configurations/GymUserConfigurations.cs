using GymManagmentSystemG06.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystemG06.Configurations
{
    public class GymUserConfigurations<TUser> : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(U => U.Name).HasColumnType("varchar(50)");
            builder.Property(U => U.Email).HasColumnType("varchar(100)");
            builder.Property(U => U.Phone).HasColumnType("varchar(11)");

            builder.HasIndex(U => U.Email).IsUnique();
            builder.HasIndex(U => U.Phone).IsUnique();

            //builder.OwnsOne(U => U.Address);
            builder.ComplexProperty(U => U.Address);


            builder.ToTable(X =>
            {
                X.HasCheckConstraint("EmailCheckConstraint", "Email like '_%@_%._%' ");
                X.HasCheckConstraint("PhoneCheckConstraint", "LEN(Phone) = 11 And (Phone Like '011%' or Phone Like '012%' or Phone Like '015%' or Phone Like '010%')");
            });
        }
    }
}
