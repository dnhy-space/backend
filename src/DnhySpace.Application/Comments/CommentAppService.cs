using System;
using System.Linq;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Comments.Dtos;
using DnhySpace.Permissions;
using DnhySpace.Posts;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Security.Claims;

namespace DnhySpace.Comments;

public class CommentAppService : DnhySpaceAppService, ICommentAppService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPostRepository _postRepository;
    private readonly ICurrentPrincipalAccessor _principalAccessor;

    public CommentAppService(
        ICommentRepository commentRepository,
        IPostRepository postRepository,
        ICurrentPrincipalAccessor principalAccessor)
    {
        _commentRepository = commentRepository;
        _postRepository = postRepository;
        _principalAccessor = principalAccessor;
    }

    [AllowAnonymous]
    public async Task<PagedResultDto<CommentDto>> GetListAsync(GetCommentsInput input)
    {
        var post = await _postRepository.FindPublicAsync(input.PostId);
        if (post == null)
        {
            throw new EntityNotFoundException(typeof(Post), input.PostId);
        }

        var maxResultCount = input.MaxResultCount <= 0 ? 50 : Math.Min(input.MaxResultCount, 100);
        var skipCount = Math.Max(input.SkipCount, 0);

        var totalCount = await _commentRepository.GetCountAsync(input.PostId);
        var comments = await _commentRepository.GetListAsync(input.PostId, skipCount, maxResultCount);

        return new PagedResultDto<CommentDto>(
            totalCount,
            comments.Select(MapToDto).ToList());
    }
[Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    
    public async Task<CommentDto> CreateAsync(CreateCommentInput input)
    {
        var post = await _postRepository.FindPublicAsync(input.PostId);
        if (post == null)
        {
            throw new EntityNotFoundException(typeof(Post), input.PostId);
        }

        var (githubId, login, name, avatar) = GetVisitorIdentity();

        var comment = new Comment(
            GuidGenerator.Create(),
            input.PostId,
            githubId,
            login,
            name,
            avatar,
            input.Content);

        await _commentRepository.InsertAsync(comment, autoSave: true);

        return MapToDto(comment);
    }
[Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    
    public async Task DeleteMineAsync(Guid id)
    {
        var comment = await _commentRepository.GetAsync(id);
        var (githubId, _, _, _) = GetVisitorIdentity();

        if (comment.AuthorGithubId != githubId)
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.NotCommentOwner);
        }

        await _commentRepository.DeleteAsync(comment, autoSave: true);
    }
[Authorize(DnhySpacePermissions.Owner)]
    
    public async Task DeleteAsync(Guid id)
    {
        await _commentRepository.DeleteAsync(id, autoSave: true);
    }

    private static CommentDto MapToDto(Comment comment)
    {
        return new CommentDto
        {
            Id = comment.Id,
            PostId = comment.PostId,
            AuthorGithubId = comment.AuthorGithubId,
            AuthorLogin = comment.AuthorLogin,
            AuthorName = comment.AuthorName,
            AuthorAvatarUrl = comment.AuthorAvatarUrl,
            Content = comment.Content,
            CreationTime = comment.CreationTime
        };
    }

    private (long GithubId, string Login, string Name, string? Avatar) GetVisitorIdentity()
    {
        var principal = _principalAccessor.Principal;

        var rawGithubId = principal?.FindFirst(VisitorAuthConstants.GithubIdClaim)?.Value;
        if (!long.TryParse(rawGithubId, out var githubId))
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.VisitorIdentityMissing);
        }

        var login = principal?.FindFirst(VisitorAuthConstants.GithubLoginClaim)?.Value
                    ?? principal?.FindFirst("preferred_username")?.Value
                    ?? $"github-{githubId}";

        var name = principal?.FindFirst(VisitorAuthConstants.DisplayNameClaim)?.Value
                   ?? login;

        var avatar = principal?.FindFirst(VisitorAuthConstants.AvatarUrlClaim)?.Value;

        return (githubId, login, name, avatar);
    }
}
