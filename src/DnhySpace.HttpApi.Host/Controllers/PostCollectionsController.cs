using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Permissions;
using DnhySpace.Posts;
using DnhySpace.Posts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace DnhySpace.Controllers;

[ApiController]
[Route("api/post-collections")]
public class PostCollectionsController : AbpControllerBase
{
    private readonly IPostCollectionAppService _collectionAppService;

    public PostCollectionsController(IPostCollectionAppService collectionAppService)
    {
        _collectionAppService = collectionAppService;
    }

    [HttpGet("public")]
    [AllowAnonymous]
    public Task<List<PostCollectionSummaryDto>> GetPublicListAsync([FromQuery] GetPublicCollectionsInput input)
    {
        return _collectionAppService.GetPublicListAsync(input);
    }

    [HttpGet("public/{id:guid}")]
    [AllowAnonymous]
    public Task<PostCollectionDetailDto> GetPublicAsync(Guid id)
    {
        return _collectionAppService.GetPublicAsync(id);
    }

    [HttpGet]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<List<PostCollectionDto>> GetListAsync([FromQuery] PostCollectionKind? kind = null)
    {
        return _collectionAppService.GetListAsync(kind);
    }

    [HttpGet("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PostCollectionDto> GetAsync(Guid id)
    {
        return _collectionAppService.GetAsync(id);
    }

    [HttpPost]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PostCollectionDto> CreateAsync([FromBody] CreateUpdatePostCollectionDto input)
    {
        return _collectionAppService.CreateAsync(input);
    }

    [HttpPut("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<PostCollectionDto> UpdateAsync(Guid id, [FromBody] CreateUpdatePostCollectionDto input)
    {
        return _collectionAppService.UpdateAsync(id, input);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task DeleteAsync(Guid id)
    {
        return _collectionAppService.DeleteAsync(id);
    }
}
