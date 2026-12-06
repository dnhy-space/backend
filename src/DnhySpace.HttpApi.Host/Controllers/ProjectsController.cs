using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Permissions;
using DnhySpace.Projects;
using DnhySpace.Projects.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace DnhySpace.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : AbpControllerBase
{
    private readonly IProjectAppService _projectAppService;

    public ProjectsController(IProjectAppService projectAppService)
    {
        _projectAppService = projectAppService;
    }

    [HttpGet("public")]
    [AllowAnonymous]
    public Task<List<ProjectDto>> GetPublicListAsync()
    {
        return _projectAppService.GetPublicListAsync();
    }

    [HttpGet]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<List<ProjectDto>> GetListAsync()
    {
        return _projectAppService.GetListAsync();
    }

    [HttpGet("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<ProjectDto> GetAsync(Guid id)
    {
        return _projectAppService.GetAsync(id);
    }

    [HttpPost]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<ProjectDto> CreateAsync([FromBody] CreateUpdateProjectInput input)
    {
        return _projectAppService.CreateAsync(input);
    }

    [HttpPut("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task<ProjectDto> UpdateAsync(Guid id, [FromBody] CreateUpdateProjectInput input)
    {
        return _projectAppService.UpdateAsync(id, input);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
    public Task DeleteAsync(Guid id)
    {
        return _projectAppService.DeleteAsync(id);
    }
}
