using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Permissions;
using DnhySpace.Schedules;
using DnhySpace.Schedules.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace DnhySpace.Controllers;

[ApiController]
[Route("api/schedules")]
[Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
public class SchedulesController : AbpControllerBase
{
    private readonly IScheduleAppService _scheduleAppService;

    public SchedulesController(IScheduleAppService scheduleAppService)
    {
        _scheduleAppService = scheduleAppService;
    }

    [HttpGet]
    public Task<List<ScheduleItemDto>> GetListAsync([FromQuery] GetSchedulesInput input)
    {
        return _scheduleAppService.GetListAsync(input);
    }

    [HttpGet("{id:guid}")]
    public Task<ScheduleItemDto> GetAsync(Guid id)
    {
        return _scheduleAppService.GetAsync(id);
    }

    [HttpPost]
    public Task<ScheduleItemDto> CreateAsync([FromBody] CreateUpdateScheduleItemInput input)
    {
        return _scheduleAppService.CreateAsync(input);
    }

    [HttpPut("{id:guid}")]
    public Task<ScheduleItemDto> UpdateAsync(Guid id, [FromBody] CreateUpdateScheduleItemInput input)
    {
        return _scheduleAppService.UpdateAsync(id, input);
    }

    [HttpDelete("{id:guid}")]
    public Task DeleteAsync(Guid id)
    {
        return _scheduleAppService.DeleteAsync(id);
    }

    [HttpPost("{id:guid}/toggle")]
    public Task<ScheduleItemDto> ToggleAsync(Guid id)
    {
        return _scheduleAppService.ToggleAsync(id);
    }
}
