using System;
using System.Text.RegularExpressions;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace DnhySpace.Deadlines;

/// <summary>
/// 带到期日期的项目，进度按开始日期到到期日期的时间流逝自动计算。
/// </summary>
public class Deadline : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    private static readonly Regex AccentColorPattern = new(
        "^#(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{6})$",
        RegexOptions.Compiled);

    public Guid? TenantId { get; private set; }

    public string ProjectName { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public DateTime StartDate { get; private set; }

    public DateTime DueDate { get; private set; }

    public string? AccentColor { get; private set; }

    public int SortOrder { get; private set; }

    protected Deadline()
    {
    }

    public Deadline(
        Guid id,
        string projectName,
        DateTime startDate,
        DateTime dueDate,
        string? description = null,
        string? accentColor = null,
        int sortOrder = 0) : base(id)
    {
        SetProjectName(projectName);
        SetDateRange(startDate, dueDate);
        SetDescription(description);
        SetAccentColor(accentColor);
        SetSortOrder(sortOrder);
    }

    public Deadline SetProjectName(string projectName)
    {
        ProjectName = Check.NotNullOrWhiteSpace(
            projectName,
            nameof(projectName),
            DeadlineConsts.MaxProjectNameLength).Trim();
        return this;
    }

    public Deadline SetDateRange(DateTime startDate, DateTime dueDate)
    {
        if (dueDate.Date < startDate.Date)
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.InvalidDeadlineDateRange);
        }

        StartDate = startDate.Date;
        DueDate = dueDate.Date;
        return this;
    }

    public Deadline SetDescription(string? description)
    {
        if (!description.IsNullOrWhiteSpace())
        {
            Check.Length(description!, nameof(description), DeadlineConsts.MaxDescriptionLength);
        }

        Description = description?.Trim();
        return this;
    }

    public Deadline SetAccentColor(string? accentColor)
    {
        var value = accentColor?.Trim();

        if (value.IsNullOrWhiteSpace())
        {
            AccentColor = null;
            return this;
        }

        Check.Length(value!, nameof(accentColor), DeadlineConsts.MaxAccentColorLength);

        if (!AccentColorPattern.IsMatch(value!))
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.InvalidDeadlineAccentColor);
        }

        AccentColor = value;
        return this;
    }

    public Deadline SetSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
        return this;
    }
}
