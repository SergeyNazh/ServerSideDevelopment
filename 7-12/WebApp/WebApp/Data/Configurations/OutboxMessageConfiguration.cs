using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApp.Data.Entities;
using WebApp.Data.Enums;

namespace WebApp.Data.Configurations
{
    public sealed class OutboxMessageConfiguration : BaseEntityConfiguration<OutboxMessage>
    {
        public override void Configure(EntityTypeBuilder<OutboxMessage> builder)
        {
            base.Configure(builder);

            builder
                .Property(static e => e.Status)
                .HasConversion(
                    v => (byte)v,
                    v => (OutboxMessageStatusType)v);
        }
    }
}
