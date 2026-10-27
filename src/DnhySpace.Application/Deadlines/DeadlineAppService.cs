using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DnhySpace.Deadlines.Dtos;
using DnhySpace.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace DnhySpace.Deadlines;

public class DeadlineAppService : DnhySpaceAppService, IDeadlineAppService
{
    private readonly IDeadlineRepository _deadlineRepository;

    public DeadlineAppService(IDeadlineRepository deadlineRepository)
    {
        _deadlineRepository = deadlineRepository;
    }

    [AllowAnonymous]
    public async Task<List<DeadlineDto>> GetPublicListAsync()
    {
        var items = await _deadlineRepository.GetListAsync();
        return items.Select(MapToDto).ToList();
    }

    [AllowAnonymous]
    public async Task<DeadlineVersionDto> GetPublicVersionAsync()
    {
        var lastChangedAt = await _deadlineRepository.GetLastChangedAtAsync();

        return new DeadlineVersionDto
        {
            Version = lastChangedAt?.Ticks.ToString() ?? "0"
        };
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<List<DeadlineDto>> GetListAsync()
    {
        var items = await _deadlineRepository.GetListAsync();
        return items.Select(MapToDto).ToList();
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<DeadlineDto> GetAsync(Guid id)
    {
        var item = await _deadlineRepository.GetAsync(id);
        return MapToDto(item);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<DeadlineDto> CreateAsync(CreateUpdateDeadlineInput input)
    {
        var item = new Deadline(
            GuidGenerator.Create(),
            input.ProjectName,
            ToLocalDate(input.StartDate),
            ToLocalDate(input.DueDate),
            input.Description,
            input.AccentColor,
            input.SortOrder);

        await _deadlineRepository.InsertAsync(item, autoSave: true);
        return MapToDto(item);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task<DeadlineDto> UpdateAsync(Guid id, CreateUpdateDeadlineInput input)
    {
        var item = await _deadlineRepository.GetAsync(id);

        item.SetProjectName(input.ProjectName)
            .SetDateRange(ToLocalDate(input.StartDate), ToLocalDate(input.DueDate))
            .SetDescription(input.Description)
            .SetAccentColor(input.AccentColor)
            .SetSortOrder(input.SortOrder);

        await _deadlineRepository.UpdateAsync(item, autoSave: true);
        return MapToDto(item);
    }

    [Authorize(DnhySpacePermissions.Owner)]
    public async Task DeleteAsync(Guid id)
    {
        await _deadlineRepository.DeleteAsync(id, autoSave: true);
    }

    private DeadlineDto MapToDto(Deadline item)
    {
        var today = GetAppToday();
        var totalDays = (item.DueDate.Date - item.StartDate.Date).TotalDays;
        var elapsedDays = (today - item.StartDate.Date).TotalDays;

        var progress = totalDays <= 0
            ? (today >= item.DueDate.Date ? 100 : 0)
            : (int)Math.Round(Math.Clamp(elapsedDays / totalDays, 0d, 1d) * 100);

        var daysRemaining = (item.DueDate.Date - today).Days;

        var status = daysRemaining < 0
            ? DeadlineStatus.Overdue
            : daysRemaining <= DeadlineConsts.DueSoonThresholdDays
                ? DeadlineStatus.DueSoon
                : DeadlineStatus.Active;

        return new DeadlineDto
        {
            Id = item.Id,
            ProjectName = item.ProjectName,
            Description = item.Description,
            StartDate = item.StartDate,
            DueDate = item.DueDate,
            AccentColor = item.AccentColor,
            SortOrder = item.SortOrder,
            ProgressPercent = progress,
            DaysRemaining = daysRemaining,
            Status = status,
            CreationTime = item.CreationTime
        };
    }

    private static readonly TimeZoneInfo AppTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai");

    private static DateTime GetAppToday()
    {
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, AppTimeZone).Date;
    }

    private static DateTime ToLocalDate(DateTime value)
    {
        var local = value.Kind switch
        {
            DateTimeKind.Utc => TimeZoneInfo.ConvertTimeFromUtc(value, AppTimeZone),
            DateTimeKind.Local => value,
            _ => value
        };

        return local.Date;
    }
}
