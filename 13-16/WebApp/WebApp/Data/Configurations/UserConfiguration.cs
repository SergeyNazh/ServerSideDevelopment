using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApp.Data.Entities;

namespace WebApp.Data.Configurations
{
    public sealed class UserConfiguration : BaseEntityConfiguration<User>
    {
        public override void Configure(EntityTypeBuilder<User> builder)
        {
            base.Configure(builder);

            builder
                .HasAlternateKey(static e => e.Email);

            builder
                .HasMany(static e => e.Roles)
                .WithMany();
        }
    }
}
