using System;
using System.Threading.Tasks;
using DnhySpace.Permissions;
using DnhySpace.Posts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DnhySpace.Posts;

public interface IPostAppService : IApplicationService
{
    [HttpGet("public")]
    [AllowAnonymous]
    Task<PagedResultDto<PostListItemDto>> GetPublicListAsync(GetPublicPostsInput input);

    [HttpGet("public/{id}")]
    [AllowAnonymous]
    Task<PostDto> GetPublicAsync(Guid id);

    [HttpGet("public/version")]
    [AllowAnonymous]
    Task<PostVersionDto> GetPublicVersionAsync();

    [HttpGet]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PagedResultDto<PostListItemDto>> GetListAsync(GetAdminPostsInput input);

    [HttpGet("{id}")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PostDto> GetAsync(Guid id);

    [HttpPost]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PostDto> CreateAsync(CreateUpdatePostDto input);

    [HttpPut("{id}")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PostDto> UpdateAsync(Guid id, CreateUpdatePostDto input);

    [HttpDelete("{id}")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task DeleteAsync(Guid id);

    [HttpPost("{id}/publish")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PostDto> PublishAsync(Guid id);

    [HttpPost("{id}/hide")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PostDto> HideAsync(Guid id);

    [HttpPost("{id}/archive")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PostDto> ArchiveAsync(Guid id);

    [HttpPost("{id}/unarchive")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PostDto> UnarchiveAsync(Guid id);
}
