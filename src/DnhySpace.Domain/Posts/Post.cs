using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace DnhySpace.Posts;

/// <summary>
/// 一条随想、手记或文稿。
/// </summary>
public class Post : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }

    public PostType Type { get; private set; }

    /// <summary>所属专栏（手记）或分类（文稿），随想为空。</summary>
    public Guid? CollectionId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Summary { get; private set; } = string.Empty;

    /// <summary>Markdown 原文。</summary>
    public string Content { get; private set; } = string.Empty;

    public PostVisibility Visibility { get; private set; }

    /// <summary>该内容在时间线上的时间点（UTC）。</summary>
    public DateTime OccurredAt { get; private set; }

    /// <summary>归档后不在前台展示，仅后台可见。</summary>
    public bool IsArchived { get; private set; }

    protected Post()
    {
    }

    public Post(
        Guid id,
        PostType type,
        string? title,
        string content,
        PostVisibility visibility,
        DateTime occurredAt) : base(id)
    {
        Type = type;
        SetTitle(title);
        SetContent(content);
        Visibility = visibility;
        OccurredAt = occurredAt;
    }

    public Post SetTitle(string? title)
    {
        title = title?.Trim();

        if (!title.IsNullOrWhiteSpace())
        {
            Check.Length(title!, nameof(title), PostConsts.MaxTitleLength);
        }

        Title = title ?? string.Empty;
        return this;
    }

    public Post SetContent(string content)
    {
        Check.NotNullOrWhiteSpace(content, nameof(content), PostConsts.MaxContentLength);
        Content = content.Trim();
        Summary = BuildSummary(Content);
        return this;
    }

    public Post SetType(PostType type)
    {
        Type = type;
        return this;
    }

    public Post SetCollection(Guid? collectionId)
    {
        CollectionId = collectionId;
        return this;
    }

    public Post SetVisibility(PostVisibility visibility)
    {
        Visibility = visibility;
        return this;
    }

    public Post SetOccurredAt(DateTime occurredAt)
    {
        OccurredAt = occurredAt;
        return this;
    }

    public Post Publish() => SetVisibility(PostVisibility.Public);

    public Post Hide() => SetVisibility(PostVisibility.Private);

    public Post Archive()
    {
        IsArchived = true;
        return this;
    }

    public Post Unarchive()
    {
        IsArchived = false;
        return this;
    }

    private static string BuildSummary(string content)
    {
        var plain = content
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Replace("#", string.Empty)
            .Replace("`", string.Empty)
            .Replace("*", string.Empty)
            .Replace(">", string.Empty)
            .Trim();

        while (plain.Contains("  ", StringComparison.Ordinal))
        {
            plain = plain.Replace("  ", " ", StringComparison.Ordinal);
        }

        return plain.Length <= PostConsts.SummaryLength
            ? plain
            : plain[..PostConsts.SummaryLength] + "…";
    }
}
