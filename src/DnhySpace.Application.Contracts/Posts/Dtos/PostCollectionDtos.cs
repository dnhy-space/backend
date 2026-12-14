using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DnhySpace.Posts;

namespace DnhySpace.Posts.Dtos;

public class PostCollectionDto
{
    public Guid Id { get; set; }

    public PostCollectionKind Kind { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Icon { get; set; }

    public string? Description { get; set; }

    public int SortOrder { get; set; }

    /// <summary>当前集合下的内容数量。</summary>
    public int PostCount { get; set; }

    /// <summary>集合内最近一篇内容的时间，用于展示“最近更新”。</summary>
    public DateTime? LastUpdatedAt { get; set; }

    public DateTime CreationTime { get; set; }
}

/// <summary>悬停菜单使用：集合信息 + 最近内容。</summary>
public class PostCollectionSummaryDto : PostCollectionDto
{
    public List<PostListItemDto> RecentPosts { get; set; } = new();
}

/// <summary>集合详情页使用：集合信息 + 时间轴内容。</summary>
public class PostCollectionDetailDto : PostCollectionDto
{
    public int TotalCount { get; set; }

    public List<PostListItemDto> Items { get; set; } = new();
}

public class GetPublicCollectionsInput
{
    public PostCollectionKind Kind { get; set; } = PostCollectionKind.Column;

    /// <summary>每个集合返回的最近内容条数。</summary>
    public int RecentCount { get; set; } = 5;
}

public class CreateUpdatePostCollectionDto
{
    public PostCollectionKind Kind { get; set; } = PostCollectionKind.Column;

    [Required]
    [MaxLength(PostCollectionConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(PostCollectionConsts.MaxIconLength)]
    public string? Icon { get; set; }

    [MaxLength(PostCollectionConsts.MaxDescriptionLength)]
    public string? Description { get; set; }

    public int SortOrder { get; set; }
}
