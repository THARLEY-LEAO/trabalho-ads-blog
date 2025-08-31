using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infra.Storage.Mappings;

public class PostMapping : IEntityTypeConfiguration<PostEntity>
{
    public void Configure(EntityTypeBuilder<PostEntity> builder)
    {
        builder.ToTable("Posts", "dbo");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
               .IsRequired()
               .ValueGeneratedOnAdd();

        builder.Property(p => p.AuthorId)
               .IsRequired();

        builder.Property(p => p.Title)
               .IsRequired();

        builder.Property(p => p.Content)
               .IsRequired();

        builder.Property(p => p.CreatedAt)
               .IsRequired();

        builder.HasOne(p => p.Author)
               .WithMany(u => u.Posts)
               .HasForeignKey(p => p.AuthorId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
