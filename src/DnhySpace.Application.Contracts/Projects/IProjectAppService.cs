using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DnhySpace.Projects.Dtos;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Services;

namespace DnhySpace.Projects;

public interface IProjectAppService : IApplicationService
{
    [HttpGet("public")]
    Task<List<ProjectDto>> GetPublicListAsync();

    [HttpGet]
    Task<List<ProjectDto>> GetListAsync();

    [HttpGet("{id}")]
    Task<ProjectDto> GetAsync(Guid id);

    [HttpPost]
    Task<ProjectDto> CreateAsync(CreateUpdateProjectInput input);

    [HttpPut("{id}")]
    Task<ProjectDto> UpdateAsync(Guid id, CreateUpdateProjectInput input);

    [HttpDelete("{id}")]
    Task DeleteAsync(Guid id);
}
