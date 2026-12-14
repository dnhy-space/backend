using System.Collections.Generic;
using DnhySpace.Comments.Dtos;

namespace DnhySpace.Dashboard.Dtos;

public class DashboardSummaryDto
{
    public long NoteCountThisMonth { get; set; }

    public long ManuscriptCountThisMonth { get; set; }

    public long ThoughtCountThisMonth { get; set; }

    public long PublicCount { get; set; }

    public long PrivateCount { get; set; }

    public long PendingScheduleCount { get; set; }

    public long CompletedScheduleCount { get; set; }

    public long TotalCommentCount { get; set; }

    public long TotalLikeCount { get; set; }

    public List<CommentDto> RecentComments { get; set; } = new();
}
