using DnhySpace.Comments;
using DnhySpace.Deadlines;
using DnhySpace.Posts;
using DnhySpace.Projects;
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

        builder.HasIndex(x => new { x.IsArchived, x.Visibility, x.OccurredAt });
        builder.HasIndex(x => new { x.Type, x.OccurredAt });
        builder.HasIndex(x => x.CollectionId);
    }
}

public class PostCollectionConfiguration : IEntityTypeConfiguration<PostCollection>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<PostCollection> builder)
    {
        builder.ToTable(DnhySpaceConsts.DbTablePrefix + "PostCollections", DnhySpaceConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(x => x.Name)
            .HasMaxLength(PostCollectionConsts.MaxNameLength)
            .IsRequired();

        builder.Property(x => x.Icon)
            .HasMaxLength(PostCollectionConsts.MaxIconLength);

        builder.Property(x => x.Description)
            .HasMaxLength(PostCollectionConsts.MaxDescriptionLength);

        builder.HasIndex(x => new { x.Kind, x.SortOrder });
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

public class DeadlineConfiguration : IEntityTypeConfiguration<Deadline>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Deadline> builder)
    {
        builder.ToTable(DnhySpaceConsts.DbTablePrefix + "Deadlines", DnhySpaceConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(x => x.ProjectName).HasMaxLength(DeadlineConsts.MaxProjectNameLength).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(DeadlineConsts.MaxDescriptionLength);
        builder.Property(x => x.AccentColor).HasMaxLength(DeadlineConsts.MaxAccentColorLength);

        builder.HasIndex(x => new { x.SortOrder, x.DueDate });
        builder.HasIndex(x => x.DueDate);
    }
}

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Project> builder)
    {
        builder.ToTable(DnhySpaceConsts.DbTablePrefix + "Projects", DnhySpaceConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(x => x.Name).HasMaxLength(ProjectConsts.MaxNameLength).IsRequired();
        builder.Property(x => x.Url).HasMaxLength(ProjectConsts.MaxUrlLength).IsRequired();
        builder.Property(x => x.AvatarUrl).HasMaxLength(ProjectConsts.MaxAvatarUrlLength);

        builder.HasIndex(x => x.SortOrder);
    }
}
