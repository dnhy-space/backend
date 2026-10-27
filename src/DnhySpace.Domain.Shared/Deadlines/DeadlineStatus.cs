namespace DnhySpace.Deadlines;

/// <summary>
/// 根据到期日期计算出的状态。
/// </summary>
public enum DeadlineStatus
{
    /// <summary>进行中。</summary>
    Active = 1,

    /// <summary>即将到期。</summary>
    DueSoon = 2,

    /// <summary>已过期。</summary>
    Overdue = 3
}
