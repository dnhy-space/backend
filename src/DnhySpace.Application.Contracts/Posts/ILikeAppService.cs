using System;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Posts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Services;

namespace DnhySpace.Posts;

public interface ILikeAppService : IApplicationService
{
    [HttpPost("toggle")]
    [Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    Task<PostLikeResultDto> ToggleAsync(ToggleLikeInput input);

    [HttpGet("{postId}/status")]
    [Authorize(AuthenticationSchemes = VisitorAuthConstants.Scheme)]
    Task<PostLikeResultDto> GetStatusAsync(Guid postId);
}
