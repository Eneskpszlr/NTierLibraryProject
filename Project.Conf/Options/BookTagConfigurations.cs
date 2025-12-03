using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Entities.Models;

namespace Project.Conf.Options
{
    public class BookTagConfigurations : BaseConfigurations<BookTag>
    {
        public override void Configure(EntityTypeBuilder<BookTag> builder)
        {
            base.Configure(builder);
            builder.HasIndex(x => new { x.BookId, x.TagId }).IsUnique();

            builder.HasOne(x => x.Book).WithMany(b => b.BookTags).HasForeignKey(x => x.BookId);

            builder.HasOne(x => x.Tag).WithMany(t => t.BookTags).HasForeignKey(x => x.TagId);
        }
    }
}
