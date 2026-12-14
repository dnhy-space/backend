using System;
using Volo.Abp.Application.Dtos;
using DnhySpace.Posts;

namespace DnhySpace.Posts.Dtos;

public class GetPublicPostsInput : PagedResultRequestDto
{
    public PostType? Type { get; set; }

    public Guid? CollectionId { get; set; }

    public DateTime? From { get; set; }

    public DateTime? To { get; set; }
}

public class GetAdminPostsInput : PagedResultRequestDto
{
    public string? Filter { get; set; }

    public PostType? Type { get; set; }

    public Guid? CollectionId { get; set; }

    public PostVisibility? Visibility { get; set; }

    public bool? IsArchived { get; set; }
}
