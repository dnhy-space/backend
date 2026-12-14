using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace DnhySpace.Posts;

/// <summary>
/// 内容集合：手记的专栏或文稿的分类，通过 <see cref="Kind"/> 区分用途。
/// </summary>
public class PostCollection : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }

    public PostCollectionKind Kind { get; private set; }

    public string Name { get; private set; } = string.Empty;

    /// <summary>图标：emoji 或图片地址，可为空。</summary>
    public string? Icon { get; private set; }

    /// <summary>专栏简介，可为空。</summary>
    public string? Description { get; private set; }

    public int SortOrder { get; private set; }

    protected PostCollection()
    {
    }

    public PostCollection(
        Guid id,
        PostCollectionKind kind,
        string name,
        string? icon = null,
        string? description = null,
        int sortOrder = 0) : base(id)
    {
        Kind = kind;
        SetName(name);
        SetIcon(icon);
        SetDescription(description);
        SetSortOrder(sortOrder);
    }

    public PostCollection SetKind(PostCollectionKind kind)
    {
        Kind = kind;
        return this;
    }

    public PostCollection SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            PostCollectionConsts.MaxNameLength).Trim();
        return this;
    }

    public PostCollection SetIcon(string? icon)
    {
        var value = icon?.Trim();

        if (value.IsNullOrWhiteSpace())
        {
            Icon = null;
            return this;
        }

        Check.Length(value!, nameof(icon), PostCollectionConsts.MaxIconLength);
        Icon = value;
        return this;
    }

    public PostCollection SetDescription(string? description)
    {
        var value = description?.Trim();

        if (value.IsNullOrWhiteSpace())
        {
            Description = null;
            return this;
        }

        Check.Length(value!, nameof(description), PostCollectionConsts.MaxDescriptionLength);
        Description = value;
        return this;
    }

    public PostCollection SetSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
        return this;
    }
}
