using System;
using DnhySpace.Schedules;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace DnhySpace.Schedules;

/// <summary>
/// 日程条目，仅站点所有者可见。
/// </summary>
public class ScheduleItem : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public DateTime StartTime { get; private set; }

    public DateTime? EndTime { get; private set; }

    public bool AllDay { get; private set; }

    public string? Notes { get; private set; }

    public bool IsCompleted { get; private set; }

    protected ScheduleItem()
    {
    }

    public ScheduleItem(
        Guid id,
        string title,
        DateTime startTime,
        DateTime? endTime = null,
        bool allDay = false,
        string? notes = null) : base(id)
    {
        SetTitle(title);
        SetTimeRange(startTime, endTime, allDay);
        SetNotes(notes);
    }

    public ScheduleItem SetTitle(string title)
    {
        Title = Check.NotNullOrWhiteSpace(title, nameof(title), ScheduleItemConsts.MaxTitleLength).Trim();
        return this;
    }

    public ScheduleItem SetTimeRange(DateTime startTime, DateTime? endTime, bool allDay)
    {
        if (endTime.HasValue && endTime.Value < startTime)
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.InvalidScheduleTimeRange);
        }

        StartTime = startTime;
        EndTime = endTime;
        AllDay = allDay;
        return this;
    }

    public ScheduleItem SetNotes(string? notes)
    {
        if (!notes.IsNullOrWhiteSpace())
        {
            Check.Length(notes!, nameof(notes), ScheduleItemConsts.MaxNotesLength);
        }

        Notes = notes?.Trim();
        return this;
    }

    public ScheduleItem SetCompleted(bool isCompleted)
    {
        IsCompleted = isCompleted;
        return this;
    }

    public ScheduleItem ToggleCompleted()
    {
        IsCompleted = !IsCompleted;
        return this;
    }
}
