namespace DnhySpace.Deadlines;

public static class DeadlineConsts
{
    public const int MaxProjectNameLength = 200;
    public const int MaxDescriptionLength = 2000;
    public const int MaxAccentColorLength = 20;

    /// <summary>剩余天数小于等于该值时视为「即将到期」。</summary>
    public const int DueSoonThresholdDays = 3;
}
