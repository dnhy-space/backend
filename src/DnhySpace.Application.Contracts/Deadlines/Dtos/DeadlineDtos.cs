using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace DnhySpace.Deadlines.Dtos;

public class DeadlineDto
{
    public Guid Id { get; set; }

    public string ProjectName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime DueDate { get; set; }

    public string? AccentColor { get; set; }

    public int SortOrder { get; set; }

    /// <summary>已过去的时间占整体的百分比（0-100）。</summary>
    public int ProgressPercent { get; set; }

    /// <summary>距离到期还有多少天，负数表示已过期。</summary>
    public int DaysRemaining { get; set; }

    public DeadlineStatus Status { get; set; }

    public DateTime CreationTime { get; set; }
}

public class CreateUpdateDeadlineInput
{
    [Required]
    [MaxLength(DeadlineConsts.MaxProjectNameLength)]
    public string ProjectName { get; set; } = string.Empty;

    [MaxLength(DeadlineConsts.MaxDescriptionLength)]
    public string? Description { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime DueDate { get; set; }

    [MaxLength(DeadlineConsts.MaxAccentColorLength)]
    public string? AccentColor { get; set; }

    public int SortOrder { get; set; }
}

/// <summary>
/// 供前台轮询的轻量版本号，任意增删改都会改变它。
/// </summary>
public class DeadlineVersionDto
{
    public string Version { get; set; } = "0";
}
