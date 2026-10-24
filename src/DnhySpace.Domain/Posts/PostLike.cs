using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace DnhySpace.Posts;

/// <summary>
/// 访客对一条内容的点赞记录，唯一约束 (PostId, GithubUserId)。
/// </summary>
public class PostLike : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }

    public Guid PostId { get; private set; }

    public long GithubUserId { get; private set; }

    protected PostLike()
    {
    }

    public PostLike(Guid id, Guid postId, long githubUserId) : base(id)
    {
        PostId = postId;
        GithubUserId = githubUserId;
    }
}
