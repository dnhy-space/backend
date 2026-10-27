using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DnhySpace.Comments;
using DnhySpace.Permissions;
using DnhySpace.Posts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace DnhySpace.Posts;

public class PostAppService : DnhySpaceAppService, IPostAppService
{
    private static readonly TimeZoneInfo AppTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai");

    private readonly IPostRepository _postRepository;
    private readonly IPostLikeRepository _postLikeRepository;
    private readonly ICommentRepository _commentRepository;

    public PostAppService(
        IPostRepository postRepository,
        IPostLikeRepository postLikeRepository,
        ICommentRepository commentRepository)
    {
        _postRepository = postRepository;
        _postLikeRepository = postLikeRepository;
        _commentRepository = commentRepository;
    }

    [AllowAnonymous]
    public async Task<PagedResultDto<PostListItemDto>> GetPublicListAsync(GetPublicPostsInput input)
    {
        var maxResultCount = NormalizePageSize(input.MaxResultCount, 20);
        var skipCount = Math.Max(input.SkipCount, 0);

        var totalCount = await _postRepository.GetPublicCountAsync(input.Type, input.From, input.To);
        var posts = await _postRepository.GetPublicListAsync(skipCount, maxResultCount, input.Type, input.From, input.To);

        var items = await MapListAsync(posts);
        return new PagedResultDto<PostListItemDto>(totalCount, items);
    }

    [AllowAnonymous]
    public async Task<PostDto> GetPublicAsync(Guid id)
    {
        var post = await _postRepository.FindPublicAsync(id);
        if (post == null)
        {
            throw new EntityNotFoundException(typeof(Post), id);
        }

        return await MapToDtoAsync(post);
    }

    [AllowAnonymous]
    public async Task<PostVersionDto> GetPublicVersionAsync()
    {
        var lastChangedAt = await _postRepository.GetLastChangedAtAsync();

        return new PostVersionDto
        {
            Version = lastChangedAt?.Ticks.ToString() ?? "0"
        };
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PagedResultDto<PostListItemDto>> GetListAsync(GetAdminPostsInput input)
    {
        var maxResultCount = NormalizePageSize(input.MaxResultCount, 20);
        var skipCount = Math.Max(input.SkipCount, 0);

        var totalCount = await _postRepository.GetAdminCountAsync(input.Filter, input.Type, input.Visibility, input.IsArchived);
        var posts = await _postRepository.GetAdminListAsync(skipCount, maxResultCount, input.Filter, input.Type, input.Visibility, input.IsArchived);

        var items = await MapListAsync(posts);
        return new PagedResultDto<PostListItemDto>(totalCount, items);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PostDto> GetAsync(Guid id)
    {
        var post = await _postRepository.GetAsync(id);
        return await MapToDtoAsync(post);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PostDto> CreateAsync(CreateUpdatePostDto input)
    {
        var post = new Post(
            GuidGenerator.Create(),
            input.Type,
            input.Title,
            input.Content,
            input.Visibility,
            ToLocalTime(input.OccurredAt) ?? Clock.Now);

        ValidateTitle(post);

        await _postRepository.InsertAsync(post, autoSave: true);
        return await MapToDtoAsync(post);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PostDto> UpdateAsync(Guid id, CreateUpdatePostDto input)
    {
        var post = await _postRepository.GetAsync(id);

        post.SetType(input.Type)
            .SetTitle(input.Title)
            .SetContent(input.Content)
            .SetVisibility(input.Visibility)
            .SetOccurredAt(ToLocalTime(input.OccurredAt) ?? post.OccurredAt);

        ValidateTitle(post);

        await _postRepository.UpdateAsync(post, autoSave: true);
        return await MapToDtoAsync(post);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task DeleteAsync(Guid id)
    {
        await _postRepository.DeleteAsync(id, autoSave: true);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PostDto> PublishAsync(Guid id)
    {
        var post = await _postRepository.GetAsync(id);
        post.Publish();
        await _postRepository.UpdateAsync(post, autoSave: true);
        return await MapToDtoAsync(post);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PostDto> HideAsync(Guid id)
    {
        var post = await _postRepository.GetAsync(id);
        post.Hide();
        await _postRepository.UpdateAsync(post, autoSave: true);
        return await MapToDtoAsync(post);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PostDto> ArchiveAsync(Guid id)
    {
        var post = await _postRepository.GetAsync(id);
        post.Archive();
        await _postRepository.UpdateAsync(post, autoSave: true);
        return await MapToDtoAsync(post);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PostDto> UnarchiveAsync(Guid id)
    {
        var post = await _postRepository.GetAsync(id);
        post.Unarchive();
        await _postRepository.UpdateAsync(post, autoSave: true);
        return await MapToDtoAsync(post);
    }

    private static void ValidateTitle(Post post)
    {
        if (post.Type == PostType.Diary && post.Title.IsNullOrWhiteSpace())
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.TitleRequiredForDiary);
        }
    }

    private static int NormalizePageSize(int requested, int fallback)
    {
        if (requested <= 0)
        {
            return fallback;
        }

        return Math.Min(requested, 100);
    }

    private static DateTime? ToLocalTime(DateTime? value)
    {
        if (!value.HasValue)
        {
            return null;
        }

        return value.Value.Kind switch
        {
            DateTimeKind.Utc => TimeZoneInfo.ConvertTimeFromUtc(value.Value, AppTimeZone),
            _ => value.Value
        };
    }

    private async Task<List<PostListItemDto>> MapListAsync(IReadOnlyCollection<Post> posts)
    {
        if (posts.Count == 0)
        {
            return new List<PostListItemDto>();
        }

        var ids = posts.Select(x => x.Id).ToList();
        var likeCounts = await _postLikeRepository.GetCountsAsync(ids);
        var commentCounts = await _commentRepository.GetCountsAsync(ids);

        return posts.Select(post => new PostListItemDto
        {
            Id = post.Id,
            Type = post.Type,
            Title = post.Title,
            Summary = post.Summary,
            Visibility = post.Visibility,
            IsArchived = post.IsArchived,
            OccurredAt = post.OccurredAt,
            CreationTime = post.CreationTime,
            LikeCount = likeCounts.GetValueOrDefault(post.Id),
            CommentCount = commentCounts.GetValueOrDefault(post.Id),
            IsLikedByMe = false
        }).ToList();
    }

    private async Task<PostDto> MapToDtoAsync(Post post)
    {
        var likeCount = await _postLikeRepository.GetCountAsync(post.Id);
        var commentCount = await _commentRepository.GetCountAsync(post.Id);

        return new PostDto
        {
            Id = post.Id,
            Type = post.Type,
            Title = post.Title,
            Summary = post.Summary,
            Content = post.Content,
            Visibility = post.Visibility,
            IsArchived = post.IsArchived,
            OccurredAt = post.OccurredAt,
            CreationTime = post.CreationTime,
            LikeCount = likeCount,
            CommentCount = (int)commentCount,
            IsLikedByMe = false
        };
    }
}
