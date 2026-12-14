using System;
using System.ComponentModel.DataAnnotations;
using DnhySpace.Posts;

namespace DnhySpace.Posts.Dtos;

public class PostListItemDto
{
    public Guid Id { get; set; }

    public PostType Type { get; set; }

    public Guid? CollectionId { get; set; }

    public string? CollectionName { get; set; }

    public string? CollectionIcon { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public PostVisibility Visibility { get; set; }

    public bool IsArchived { get; set; }

    public DateTime OccurredAt { get; set; }

    public DateTime CreationTime { get; set; }

    public int LikeCount { get; set; }

    public int CommentCount { get; set; }

    public bool IsLikedByMe { get; set; }
}

public class PostDto : PostListItemDto
{
    public string Content { get; set; } = string.Empty;
}

public class CreateUpdatePostDto
{
    public PostType Type { get; set; } = PostType.Thought;

    /// <summary>手记填写专栏 ID，文稿填写分类 ID，随想留空。</summary>
    public Guid? CollectionId { get; set; }

    [MaxLength(PostConsts.MaxTitleLength)]
    public string? Title { get; set; }

    [Required]
    [MaxLength(PostConsts.MaxContentLength)]
    public string Content { get; set; } = string.Empty;

    public PostVisibility Visibility { get; set; } = PostVisibility.Private;

    /// <summary>为空时使用当前时间。</summary>
    public DateTime? OccurredAt { get; set; }
}

/// <summary>
/// 供前台轮询的轻量版本号，任意增删改都会改变它。
/// </summary>
public class PostVersionDto
{
    public string Version { get; set; } = "0";
}
