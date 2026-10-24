using System;
using Volo.Abp.Application.Dtos;

namespace DnhySpace.Posts.Dtos;

public class ToggleLikeInput
{
    public Guid PostId { get; set; }
}

public class PostLikeResultDto
{
    public Guid PostId { get; set; }

    public int LikeCount { get; set; }

    public bool IsLiked { get; set; }
}
