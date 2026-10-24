using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DnhySpace.Permissions;
using DnhySpace.Schedules.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Services;

namespace DnhySpace.Schedules;

public interface IScheduleAppService : IApplicationService
{
    [HttpGet]
    Task<List<ScheduleItemDto>> GetListAsync(GetSchedulesInput input);

    [HttpGet("{id}")]
    Task<ScheduleItemDto> GetAsync(Guid id);

    [HttpPost]
    Task<ScheduleItemDto> CreateAsync(CreateUpdateScheduleItemInput input);

    [HttpPut("{id}")]
    Task<ScheduleItemDto> UpdateAsync(Guid id, CreateUpdateScheduleItemInput input);

    [HttpDelete("{id}")]
    Task DeleteAsync(Guid id);

    [HttpPost("{id}/toggle")]
    Task<ScheduleItemDto> ToggleAsync(Guid id);
}
