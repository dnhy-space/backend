using System;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Comments;
using DnhySpace.Comments.Dtos;
using DnhySpace.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;

namespace DnhySpace.Controllers;

[ApiController]
[Route("api/comments")]
public class CommentsController : AbpControllerBase
{
    private readonly ICommentAppService _commentAppService;

    public CommentsController(ICommentAppService commentAppService)
    {
        _commentAppService = commentAppService;
    }

    [HttpGet]
    [AllowAnonymous]
    public Task<PagedResultDto<CommentDto>> GetListAsync([FromQuery] GetCommentsInput input)
    {
        return _commentAppService.GetListAsync(input);
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    public Task<CommentDto> CreateAsync([FromBody] CreateCommentInput input)
    {
        return _commentAppService.CreateAsync(input);
    }

    [HttpDelete("{id:guid}/mine")]
    [Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    public Task DeleteMineAsync(Guid id)
    {
        return _commentAppService.DeleteMineAsync(id);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task DeleteAsync(Guid id)
    {
        return _commentAppService.DeleteAsync(id);
    }
}
