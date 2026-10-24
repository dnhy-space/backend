using DnhySpace.Comments;
using DnhySpace.Posts;
using DnhySpace.Schedules;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace DnhySpace.EntityFrameworkCore.Configurations;

public class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Post> builder)
    {
        builder.ToTable(DnhySpaceConsts.DbTablePrefix + "Posts", DnhySpaceConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(x => x.Title)
            .HasMaxLength(PostConsts.MaxTitleLength)
            .IsRequired();

        builder.Property(x => x.Summary)
            .HasMaxLength(PostConsts.MaxSummaryLength)
            .IsRequired();

        builder.Property(x => x.Content).IsRequired();

        builder.HasIndex(x => new { x.Visibility, x.OccurredAt });
        builder.HasIndex(x => new { x.Type, x.OccurredAt });
    }
}

public class PostLikeConfiguration : IEntityTypeConfiguration<PostLike>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<PostLike> builder)
    {
        builder.ToTable(DnhySpaceConsts.DbTablePrefix + "PostLikes", DnhySpaceConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasIndex(x => new { x.PostId, x.GithubUserId }).IsUnique();
        builder.HasIndex(x => x.GithubUserId);
    }
}

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable(DnhySpaceConsts.DbTablePrefix + "Comments", DnhySpaceConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(x => x.AuthorLogin).HasMaxLength(CommentConsts.MaxGithubLoginLength).IsRequired();
        builder.Property(x => x.AuthorName).HasMaxLength(CommentConsts.MaxAuthorNameLength).IsRequired();
        builder.Property(x => x.AuthorAvatarUrl).HasMaxLength(CommentConsts.MaxAvatarUrlLength);
        builder.Property(x => x.Content).HasMaxLength(CommentConsts.MaxContentLength).IsRequired();

        builder.HasIndex(x => new { x.PostId, x.CreationTime });
        builder.HasIndex(x => x.AuthorGithubId);
    }
}

public class ScheduleItemConfiguration : IEntityTypeConfiguration<ScheduleItem>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ScheduleItem> builder)
    {
        builder.ToTable(DnhySpaceConsts.DbTablePrefix + "ScheduleItems", DnhySpaceConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(x => x.Title).HasMaxLength(ScheduleItemConsts.MaxTitleLength).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(ScheduleItemConsts.MaxNotesLength);

        builder.HasIndex(x => x.StartTime);
        builder.HasIndex(x => new { x.IsCompleted, x.StartTime });
    }
}
