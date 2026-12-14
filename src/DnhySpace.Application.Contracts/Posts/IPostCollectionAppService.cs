using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DnhySpace.Permissions;
using DnhySpace.Posts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Services;

namespace DnhySpace.Posts;

public interface IPostCollectionAppService : IApplicationService
{
    [HttpGet("public")]
    [AllowAnonymous]
    Task<List<PostCollectionSummaryDto>> GetPublicListAsync(GetPublicCollectionsInput input);

    [HttpGet("public/{id}")]
    [AllowAnonymous]
    Task<PostCollectionDetailDto> GetPublicAsync(Guid id);

    [HttpGet]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<List<PostCollectionDto>> GetListAsync(PostCollectionKind? kind = null);

    [HttpGet("{id}")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PostCollectionDto> GetAsync(Guid id);

    [HttpPost]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PostCollectionDto> CreateAsync(CreateUpdatePostCollectionDto input);

    [HttpPut("{id}")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task<PostCollectionDto> UpdateAsync(Guid id, CreateUpdatePostCollectionDto input);

    [HttpDelete("{id}")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task DeleteAsync(Guid id);
}
