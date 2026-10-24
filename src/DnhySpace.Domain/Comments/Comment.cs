using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace DnhySpace.Comments;

/// <summary>
/// 访客在日记/随想下的评论。
/// </summary>
public class Comment : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }

    public Guid PostId { get; private set; }

    public long AuthorGithubId { get; private set; }

    public string AuthorLogin { get; private set; } = string.Empty;

    public string AuthorName { get; private set; } = string.Empty;

    public string? AuthorAvatarUrl { get; private set; }

    public string Content { get; private set; } = string.Empty;

    protected Comment()
    {
    }

    public Comment(
        Guid id,
        Guid postId,
        long authorGithubId,
        string authorLogin,
        string authorName,
        string? authorAvatarUrl,
        string content) : base(id)
    {
        PostId = postId;
        AuthorGithubId = authorGithubId;
        AuthorLogin = Check.NotNullOrWhiteSpace(authorLogin, nameof(authorLogin), CommentConsts.MaxGithubLoginLength).Trim();
        AuthorName = Check.NotNullOrWhiteSpace(authorName, nameof(authorName), CommentConsts.MaxAuthorNameLength).Trim();
        AuthorAvatarUrl = authorAvatarUrl is { Length: > CommentConsts.MaxAvatarUrlLength }
            ? authorAvatarUrl[..CommentConsts.MaxAvatarUrlLength]
            : authorAvatarUrl;
        SetContent(content);
    }

    public Comment SetContent(string content)
    {
        Content = Check.NotNullOrWhiteSpace(content, nameof(content), CommentConsts.MaxContentLength).Trim();
        return this;
    }
}
