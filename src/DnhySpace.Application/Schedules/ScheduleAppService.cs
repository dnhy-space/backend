using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DnhySpace.Permissions;
using DnhySpace.Schedules.Dtos;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Domain.Entities;

namespace DnhySpace.Schedules;

[Authorize(DnhySpacePermissions.Owner)]
public class ScheduleAppService : DnhySpaceAppService, IScheduleAppService
{
    private readonly IScheduleItemRepository _scheduleItemRepository;

    public ScheduleAppService(IScheduleItemRepository scheduleItemRepository)
    {
        _scheduleItemRepository = scheduleItemRepository;
    }

    public async Task<List<ScheduleItemDto>> GetListAsync(GetSchedulesInput input)
    {
        var from = ToLocalTime(input.From);
        var to = ToLocalTime(input.To);

        if (to <= from)
        {
            to = from.AddMonths(1);
        }

        var items = await _scheduleItemRepository.GetListAsync(from, to);
        return items.Select(MapToDto).ToList();
    }

    public async Task<ScheduleItemDto> GetAsync(Guid id)
    {
        var item = await _scheduleItemRepository.GetAsync(id);
        return MapToDto(item);
    }

    public async Task<ScheduleItemDto> CreateAsync(CreateUpdateScheduleItemInput input)
    {
        var item = new ScheduleItem(
            GuidGenerator.Create(),
            input.Title,
            ToLocalTime(input.StartTime),
            input.EndTime.HasValue ? ToLocalTime(input.EndTime.Value) : null,
            input.AllDay,
            input.Notes);

        item.SetCompleted(input.IsCompleted);

        await _scheduleItemRepository.InsertAsync(item, autoSave: true);
        return MapToDto(item);
    }

    public async Task<ScheduleItemDto> UpdateAsync(Guid id, CreateUpdateScheduleItemInput input)
    {
        var item = await _scheduleItemRepository.GetAsync(id);

        item.SetTitle(input.Title)
            .SetTimeRange(
                ToLocalTime(input.StartTime),
                input.EndTime.HasValue ? ToLocalTime(input.EndTime.Value) : null,
                input.AllDay)
            .SetNotes(input.Notes)
            .SetCompleted(input.IsCompleted);

        await _scheduleItemRepository.UpdateAsync(item, autoSave: true);
        return MapToDto(item);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _scheduleItemRepository.DeleteAsync(id, autoSave: true);
    }

    public async Task<ScheduleItemDto> ToggleAsync(Guid id)
    {
        var item = await _scheduleItemRepository.GetAsync(id);
        item.ToggleCompleted();

        await _scheduleItemRepository.UpdateAsync(item, autoSave: true);
        return MapToDto(item);
    }

    private static ScheduleItemDto MapToDto(ScheduleItem item)
    {
        return new ScheduleItemDto
        {
            Id = item.Id,
            Title = item.Title,
            StartTime = item.StartTime,
            EndTime = item.EndTime,
            AllDay = item.AllDay,
            Notes = item.Notes,
            IsCompleted = item.IsCompleted,
            CreationTime = item.CreationTime
        };
    }

    private static readonly TimeZoneInfo AppTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai");

    private static DateTime ToLocalTime(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => TimeZoneInfo.ConvertTimeFromUtc(value, AppTimeZone),
            DateTimeKind.Local => value,
            _ => value
        };
    }
}
