using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Deadlines;
using DnhySpace.Deadlines.Dtos;
using DnhySpace.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace DnhySpace.Controllers;

[ApiController]
[Route("api/deadlines")]
public class DeadlinesController : AbpControllerBase
{
    private readonly IDeadlineAppService _deadlineAppService;

    public DeadlinesController(IDeadlineAppService deadlineAppService)
    {
        _deadlineAppService = deadlineAppService;
    }

    [HttpGet("public")]
    [AllowAnonymous]
    public Task<List<DeadlineDto>> GetPublicListAsync()
    {
        return _deadlineAppService.GetPublicListAsync();
    }

    [HttpGet("public/version")]
    [AllowAnonymous]
    public Task<DeadlineVersionDto> GetPublicVersionAsync()
    {
        return _deadlineAppService.GetPublicVersionAsync();
    }

    [HttpGet]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<List<DeadlineDto>> GetListAsync()
    {
        return _deadlineAppService.GetListAsync();
    }

    [HttpGet("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<DeadlineDto> GetAsync(Guid id)
    {
        return _deadlineAppService.GetAsync(id);
    }

    [HttpPost]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<DeadlineDto> CreateAsync([FromBody] CreateUpdateDeadlineInput input)
    {
        return _deadlineAppService.CreateAsync(input);
    }

    [HttpPut("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<DeadlineDto> UpdateAsync(Guid id, [FromBody] CreateUpdateDeadlineInput input)
    {
        return _deadlineAppService.UpdateAsync(id, input);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task DeleteAsync(Guid id)
    {
        return _deadlineAppService.DeleteAsync(id);
    }
}
