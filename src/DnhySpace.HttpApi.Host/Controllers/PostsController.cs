using System;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Permissions;
using DnhySpace.Posts;
using DnhySpace.Posts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;

namespace DnhySpace.Controllers;

[ApiController]
[Route("api/posts")]
public class PostsController : AbpControllerBase
{
    private readonly IPostAppService _postAppService;

    public PostsController(IPostAppService postAppService)
    {
        _postAppService = postAppService;
    }

    [HttpGet("public")]
    [AllowAnonymous]
    public Task<PagedResultDto<PostListItemDto>> GetPublicListAsync([FromQuery] GetPublicPostsInput input)
    {
        return _postAppService.GetPublicListAsync(input);
    }

    [HttpGet("public/{id:guid}")]
    [AllowAnonymous]
    public Task<PostDto> GetPublicAsync(Guid id)
    {
        return _postAppService.GetPublicAsync(id);
    }

    [HttpGet("public/version")]
    [AllowAnonymous]
    public Task<PostVersionDto> GetPublicVersionAsync()
    {
        return _postAppService.GetPublicVersionAsync();
    }

    [HttpGet]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PagedResultDto<PostListItemDto>> GetListAsync([FromQuery] GetAdminPostsInput input)
    {
        return _postAppService.GetListAsync(input);
    }

    [HttpGet("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PostDto> GetAsync(Guid id)
    {
        return _postAppService.GetAsync(id);
    }

    [HttpPost]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PostDto> CreateAsync([FromBody] CreateUpdatePostDto input)
    {
        return _postAppService.CreateAsync(input);
    }

    [HttpPut("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PostDto> UpdateAsync(Guid id, [FromBody] CreateUpdatePostDto input)
    {
        return _postAppService.UpdateAsync(id, input);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task DeleteAsync(Guid id)
    {
        return _postAppService.DeleteAsync(id);
    }

    [HttpPost("{id:guid}/publish")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PostDto> PublishAsync(Guid id)
    {
        return _postAppService.PublishAsync(id);
    }

    [HttpPost("{id:guid}/hide")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PostDto> HideAsync(Guid id)
    {
        return _postAppService.HideAsync(id);
    }

    [HttpPost("{id:guid}/archive")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PostDto> ArchiveAsync(Guid id)
    {
        return _postAppService.ArchiveAsync(id);
    }

    [HttpPost("{id:guid}/unarchive")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PostDto> UnarchiveAsync(Guid id)
    {
        return _postAppService.UnarchiveAsync(id);
    }
}
