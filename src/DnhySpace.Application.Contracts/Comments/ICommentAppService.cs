using System;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Comments.Dtos;
using DnhySpace.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DnhySpace.Comments;

public interface ICommentAppService : IApplicationService
{
    [HttpGet]
    [AllowAnonymous]
    Task<PagedResultDto<CommentDto>> GetListAsync(GetCommentsInput input);

    [HttpPost]
    [Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    Task<CommentDto> CreateAsync(CreateCommentInput input);

    [HttpDelete("{id}/mine")]
    [Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    Task DeleteMineAsync(Guid id);

    [HttpDelete("{id}")]
    [Authorize(DnhySpacePermissions.Owner)]
    Task DeleteAsync(Guid id);
}
