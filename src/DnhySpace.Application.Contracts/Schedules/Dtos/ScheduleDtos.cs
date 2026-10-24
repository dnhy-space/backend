using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace DnhySpace.Schedules.Dtos;

public class ScheduleItemDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public bool AllDay { get; set; }

    public string? Notes { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreationTime { get; set; }
}

public class GetSchedulesInput
{
    public DateTime From { get; set; }

    public DateTime To { get; set; }
}

public class CreateUpdateScheduleItemInput
{
    [Required]
    [MaxLength(ScheduleItemConsts.MaxTitleLength)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public bool AllDay { get; set; }

    [MaxLength(ScheduleItemConsts.MaxNotesLength)]
    public string? Notes { get; set; }

    public bool IsCompleted { get; set; }
}
