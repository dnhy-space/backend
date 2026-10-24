using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace DnhySpace.Comments.Dtos;

public class CommentDto
{
    public Guid Id { get; set; }

    public Guid PostId { get; set; }

    public long AuthorGithubId { get; set; }

    public string AuthorLogin { get; set; } = string.Empty;

    public string AuthorName { get; set; } = string.Empty;

    public string? AuthorAvatarUrl { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreationTime { get; set; }
}

public class GetCommentsInput : PagedResultRequestDto
{
    public Guid PostId { get; set; }
}

public class CreateCommentInput
{
    public Guid PostId { get; set; }

    [Required]
    [MaxLength(CommentConsts.MaxContentLength)]
    public string Content { get; set; } = string.Empty;
}
