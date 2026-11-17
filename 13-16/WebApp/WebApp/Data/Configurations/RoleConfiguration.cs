using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApp.Data.Entities;
using WebApp.Data.Enums;

namespace WebApp.Data.Configurations
{
    public sealed class RoleConfiguration : BaseEntityConfiguration<Role>
    {
        public override void Configure(EntityTypeBuilder<Role> builder)
        {
            base.Configure(builder);

            builder.HasData(
                new Role
                {
                    Id = Roles.ModeartorRoleId,
                    Name = Roles.ModeartorRoleName,
                    Priority = 1
                },
                new Role
                {
                    Id = Roles.ReaderRoleId,
                    Name = Roles.ReaderRoleName,
                    Priority = 0
                });
        }
    }
}
