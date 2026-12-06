using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DnhySpace.Permissions;
using DnhySpace.Projects.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace DnhySpace.Projects;

public class ProjectAppService : DnhySpaceAppService, IProjectAppService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectAppService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    [AllowAnonymous]
    public async Task<List<ProjectDto>> GetPublicListAsync()
    {
        var items = await _projectRepository.GetListAsync();
        return items.Select(MapToDto).ToList();
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<List<ProjectDto>> GetListAsync()
    {
        var items = await _projectRepository.GetListAsync();
        return items.Select(MapToDto).ToList();
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<ProjectDto> GetAsync(Guid id)
    {
        var item = await _projectRepository.GetAsync(id);
        return MapToDto(item);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<ProjectDto> CreateAsync(CreateUpdateProjectInput input)
    {
        var item = new Project(
            GuidGenerator.Create(),
            input.Name,
            input.Url,
            input.AvatarUrl,
            input.SortOrder);

        await _projectRepository.InsertAsync(item, autoSave: true);
        return MapToDto(item);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<ProjectDto> UpdateAsync(Guid id, CreateUpdateProjectInput input)
    {
        var item = await _projectRepository.GetAsync(id);

        item.SetName(input.Name)
            .SetUrl(input.Url)
            .SetAvatarUrl(input.AvatarUrl)
            .SetSortOrder(input.SortOrder);

        await _projectRepository.UpdateAsync(item, autoSave: true);
        return MapToDto(item);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task DeleteAsync(Guid id)
    {
        await _projectRepository.DeleteAsync(id, autoSave: true);
    }

    private static ProjectDto MapToDto(Project item)
    {
        return new ProjectDto
        {
            Id = item.Id,
            Name = item.Name,
            Url = item.Url,
            AvatarUrl = item.AvatarUrl,
            SortOrder = item.SortOrder,
            CreationTime = item.CreationTime
        };
    }
}
