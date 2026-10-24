using System;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Posts;
using DnhySpace.Posts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Security.Claims;

namespace DnhySpace.Posts;

public class LikeAppService : DnhySpaceAppService, ILikeAppService
{
    private readonly IPostRepository _postRepository;
    private readonly IPostLikeRepository _postLikeRepository;
    private readonly ICurrentPrincipalAccessor _principalAccessor;

    public LikeAppService(
        IPostRepository postRepository,
        IPostLikeRepository postLikeRepository,
        ICurrentPrincipalAccessor principalAccessor)
    {
        _postRepository = postRepository;
        _postLikeRepository = postLikeRepository;
        _principalAccessor = principalAccessor;
    }

    [Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    public async Task<PostLikeResultDto> ToggleAsync(ToggleLikeInput input)
    {
        var githubUserId = GetRequiredGithubUserId();
        var post = await _postRepository.FindPublicAsync(input.PostId);
        if (post == null)
        {
            throw new EntityNotFoundException(typeof(Post), input.PostId);
        }

        var existing = await _postLikeRepository.FindAsync(input.PostId, githubUserId);
        if (existing == null)
        {
            await _postLikeRepository.InsertAsync(
                new PostLike(GuidGenerator.Create(), input.PostId, githubUserId),
                autoSave: true);
        }
        else
        {
            await _postLikeRepository.DeleteAsync(existing, autoSave: true);
        }

        var count = await _postLikeRepository.GetCountAsync(input.PostId);

        return new PostLikeResultDto
        {
            PostId = input.PostId,
            LikeCount = count,
            IsLiked = existing == null
        };
    }

    [Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    public async Task<PostLikeResultDto> GetStatusAsync(Guid postId)
    {
        var githubUserId = GetRequiredGithubUserId();
        var likeCount = await _postLikeRepository.GetCountAsync(postId);
        var existing = await _postLikeRepository.FindAsync(postId, githubUserId);

        return new PostLikeResultDto
        {
            PostId = postId,
            LikeCount = likeCount,
            IsLiked = existing != null
        };
    }

    private long GetRequiredGithubUserId()
    {
        var raw = _principalAccessor.Principal?.FindFirst(VisitorAuthConstants.GithubIdClaim)?.Value;
        if (!long.TryParse(raw, out var githubUserId))
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.VisitorIdentityMissing);
        }

        return githubUserId;
    }
}
