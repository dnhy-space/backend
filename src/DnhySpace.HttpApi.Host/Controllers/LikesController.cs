using System;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Posts;
using DnhySpace.Posts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace DnhySpace.Controllers;

[ApiController]
[Route("api/likes")]
public class LikesController : AbpControllerBase
{
    private readonly ILikeAppService _likeAppService;

    public LikesController(ILikeAppService likeAppService)
    {
        _likeAppService = likeAppService;
    }

    [HttpPost("toggle")]
    [Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    public Task<PostLikeResultDto> ToggleAsync([FromBody] ToggleLikeInput input)
    {
        return _likeAppService.ToggleAsync(input);
    }

    [HttpGet("status/{postId:guid}")]
    [Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    public Task<PostLikeResultDto> GetStatusAsync(Guid postId)
    {
        return _likeAppService.GetStatusAsync(postId);
    }
}
