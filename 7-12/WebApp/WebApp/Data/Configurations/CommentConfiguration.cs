using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApp.Data.Entities;

namespace WebApp.Data.Configurations
{
    public sealed class CommentConfiguration : BaseEntityConfiguration<Comment>
    {
        public override void Configure(EntityTypeBuilder<Comment> builder)
        {
            base.Configure(builder);

            builder
                .HasOne<Article>()
                .WithMany(static e => e.Comments)
                .HasForeignKey(static e => e.ArticleId);

            builder
                .HasOne(static e => e.User)
                .WithMany()
                .HasForeignKey(static e => e.UserId);
        }
    }
}
