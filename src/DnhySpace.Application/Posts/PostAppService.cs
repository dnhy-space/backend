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
    private readonly IPostCollectionRepository _postCollectionRepository;
    private readonly IPostLikeRepository _postLikeRepository;
    private readonly ICommentRepository _commentRepository;

    public PostAppService(
        IPostRepository postRepository,
        IPostCollectionRepository postCollectionRepository,
        IPostLikeRepository postLikeRepository,
        ICommentRepository commentRepository)
    {
        _postRepository = postRepository;
        _postCollectionRepository = postCollectionRepository;
        _postLikeRepository = postLikeRepository;
        _commentRepository = commentRepository;
    }

    [AllowAnonymous]
    public async Task<PagedResultDto<PostListItemDto>> GetPublicListAsync(GetPublicPostsInput input)
    {
        var maxResultCount = NormalizePageSize(input.MaxResultCount, 20);
        var skipCount = Math.Max(input.SkipCount, 0);

        var totalCount = await _postRepository.GetPublicCountAsync(input.Type, input.From, input.To, input.CollectionId);
        var posts = await _postRepository.GetPublicListAsync(skipCount, maxResultCount, input.Type, input.From, input.To, input.CollectionId);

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

        var totalCount = await _postRepository.GetAdminCountAsync(input.Filter, input.Type, input.Visibility, input.IsArchived, input.CollectionId);
        var posts = await _postRepository.GetAdminListAsync(skipCount, maxResultCount, input.Filter, input.Type, input.Visibility, input.IsArchived, input.CollectionId);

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

        post.SetCollection(await ResolveCollectionIdAsync(input.Type, input.CollectionId));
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
            .SetOccurredAt(ToLocalTime(input.OccurredAt) ?? post.OccurredAt)
            .SetCollection(await ResolveCollectionIdAsync(input.Type, input.CollectionId));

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
        if (post.Type is PostType.Note or PostType.Manuscript && post.Title.IsNullOrWhiteSpace())
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.TitleRequiredForNote);
        }
    }

    private async Task<Guid?> ResolveCollectionIdAsync(PostType type, Guid? collectionId)
    {
        if (type == PostType.Thought)
        {
            if (collectionId.HasValue)
            {
                throw new BusinessException(DnhySpaceDomainErrorCodes.CollectionRequiredForThought);
            }

            return null;
        }

        if (!collectionId.HasValue)
        {
            return null;
        }

        var collection = await _postCollectionRepository.FindAsync(collectionId.Value);
        if (collection == null)
        {
            throw new EntityNotFoundException(typeof(PostCollection), collectionId.Value);
        }

        var expectedKind = type == PostType.Note
            ? PostCollectionKind.Column
            : PostCollectionKind.Category;

        if (collection.Kind != expectedKind)
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.CollectionKindMismatch);
        }

        return collection.Id;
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
        var collections = await GetCollectionsAsync(posts);

        return posts.Select(post =>
        {
            var dto = new PostListItemDto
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
            };

            ApplyCollection(dto, post, collections);
            return dto;
        }).ToList();
    }

    private async Task<PostDto> MapToDtoAsync(Post post)
    {
        var likeCount = await _postLikeRepository.GetCountAsync(post.Id);
        var commentCount = await _commentRepository.GetCountAsync(post.Id);
        var collections = await GetCollectionsAsync(new[] { post });

        var dto = new PostDto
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

        ApplyCollection(dto, post, collections);
        return dto;
    }

    private async Task<Dictionary<Guid, PostCollection>> GetCollectionsAsync(IEnumerable<Post> posts)
    {
        var collectionIds = posts
            .Where(x => x.CollectionId.HasValue)
            .Select(x => x.CollectionId!.Value)
            .Distinct()
            .ToList();

        if (collectionIds.Count == 0)
        {
            return new Dictionary<Guid, PostCollection>();
        }

        var collections = await _postCollectionRepository.GetOrderedListAsync();
        return collections
            .Where(x => collectionIds.Contains(x.Id))
            .ToDictionary(x => x.Id);
    }

    private static void ApplyCollection(
        PostListItemDto dto,
        Post post,
        IReadOnlyDictionary<Guid, PostCollection> collections)
    {
        if (!post.CollectionId.HasValue)
        {
            return;
        }

        dto.CollectionId = post.CollectionId;
        if (collections.TryGetValue(post.CollectionId.Value, out var collection))
        {
            dto.CollectionName = collection.Name;
            dto.CollectionIcon = collection.Icon;
        }
    }
}
