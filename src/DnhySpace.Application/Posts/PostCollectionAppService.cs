using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DnhySpace.Comments;
using DnhySpace.Permissions;
using DnhySpace.Posts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace DnhySpace.Posts;

public class PostCollectionAppService : DnhySpaceAppService, IPostCollectionAppService
{
    private const int MaxDetailItems = 500;

    private readonly IPostCollectionRepository _collectionRepository;
    private readonly IPostRepository _postRepository;
    private readonly IPostLikeRepository _postLikeRepository;
    private readonly ICommentRepository _commentRepository;

    public PostCollectionAppService(
        IPostCollectionRepository collectionRepository,
        IPostRepository postRepository,
        IPostLikeRepository postLikeRepository,
        ICommentRepository commentRepository)
    {
        _collectionRepository = collectionRepository;
        _postRepository = postRepository;
        _postLikeRepository = postLikeRepository;
        _commentRepository = commentRepository;
    }

    [AllowAnonymous]
    public async Task<List<PostCollectionSummaryDto>> GetPublicListAsync(GetPublicCollectionsInput input)
    {
        var take = Math.Clamp(input.RecentCount, 1, 20);
        var collections = await _collectionRepository.GetOrderedListAsync(input.Kind);
        var result = new List<PostCollectionSummaryDto>();

        foreach (var collection in collections)
        {
            var postCount = (int)await _postRepository.GetPublicCountAsync(collectionId: collection.Id);
            var recentPosts = await _postRepository.GetPublicListAsync(
                skipCount: 0,
                maxResultCount: take,
                collectionId: collection.Id);

            var dto = new PostCollectionSummaryDto();
            ApplyBase(dto, collection, postCount, recentPosts.FirstOrDefault()?.OccurredAt);
            dto.RecentPosts = await MapItemsAsync(recentPosts, collection);
            result.Add(dto);
        }

        return result;
    }

    [AllowAnonymous]
    public async Task<PostCollectionDetailDto> GetPublicAsync(Guid id)
    {
        var collection = await _collectionRepository.FindAsync(id);
        if (collection == null)
        {
            throw new EntityNotFoundException(typeof(PostCollection), id);
        }

        var totalCount = (int)await _postRepository.GetPublicCountAsync(collectionId: id);
        var posts = await _postRepository.GetPublicListAsync(
            skipCount: 0,
            maxResultCount: Math.Min(Math.Max(totalCount, 1), MaxDetailItems),
            collectionId: id);

        var dto = new PostCollectionDetailDto
        {
            TotalCount = totalCount,
            Items = await MapItemsAsync(posts, collection)
        };
        ApplyBase(dto, collection, totalCount, posts.FirstOrDefault()?.OccurredAt);
        return dto;
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<List<PostCollectionDto>> GetListAsync(PostCollectionKind? kind = null)
    {
        var collections = await _collectionRepository.GetOrderedListAsync(kind);
        var result = new List<PostCollectionDto>();

        foreach (var collection in collections)
        {
            var postCount = (int)await _postRepository.GetAdminCountAsync(collectionId: collection.Id);
            var latest = await _postRepository.GetAdminListAsync(
                skipCount: 0,
                maxResultCount: 1,
                collectionId: collection.Id);

            var dto = new PostCollectionDto();
            ApplyBase(dto, collection, postCount, latest.FirstOrDefault()?.OccurredAt);
            result.Add(dto);
        }

        return result;
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PostCollectionDto> GetAsync(Guid id)
    {
        var collection = await _collectionRepository.GetAsync(id);
        var postCount = (int)await _postRepository.GetAdminCountAsync(collectionId: id);
        var latest = await _postRepository.GetAdminListAsync(
            skipCount: 0,
            maxResultCount: 1,
            collectionId: id);

        var dto = new PostCollectionDto();
        ApplyBase(dto, collection, postCount, latest.FirstOrDefault()?.OccurredAt);
        return dto;
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PostCollectionDto> CreateAsync(CreateUpdatePostCollectionDto input)
    {
        var collection = new PostCollection(
            GuidGenerator.Create(),
            input.Kind,
            input.Name,
            input.Icon,
            input.Description,
            input.SortOrder);

        await _collectionRepository.InsertAsync(collection, autoSave: true);
        return await GetAsync(collection.Id);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<PostCollectionDto> UpdateAsync(Guid id, CreateUpdatePostCollectionDto input)
    {
        var collection = await _collectionRepository.GetAsync(id);

        collection.SetKind(input.Kind)
            .SetName(input.Name)
            .SetIcon(input.Icon)
            .SetDescription(input.Description)
            .SetSortOrder(input.SortOrder);

        await _collectionRepository.UpdateAsync(collection, autoSave: true);
        return await GetAsync(collection.Id);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task DeleteAsync(Guid id)
    {
        var posts = await _postRepository.GetAdminListAsync(
            skipCount: 0,
            maxResultCount: 1000,
            collectionId: id);

        if (posts.Count > 0)
        {
            foreach (var post in posts)
            {
                post.SetCollection(null);
            }

            await _postRepository.UpdateManyAsync(posts, autoSave: true);
        }

        await _collectionRepository.DeleteAsync(id, autoSave: true);
    }

    private async Task<List<PostListItemDto>> MapItemsAsync(
        IReadOnlyCollection<Post> posts,
        PostCollection collection)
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
            CollectionId = post.CollectionId,
            CollectionName = collection.Name,
            CollectionIcon = collection.Icon,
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

    private static void ApplyBase(
        PostCollectionDto dto,
        PostCollection collection,
        int postCount,
        DateTime? lastUpdatedAt)
    {
        dto.Id = collection.Id;
        dto.Kind = collection.Kind;
        dto.Name = collection.Name;
        dto.Icon = collection.Icon;
        dto.Description = collection.Description;
        dto.SortOrder = collection.SortOrder;
        dto.PostCount = postCount;
        dto.LastUpdatedAt = lastUpdatedAt;
        dto.CreationTime = collection.CreationTime;
    }
}
