using System;
using System.Linq;
using System.Threading.Tasks;
using DnhySpace.Comments;
using DnhySpace.Comments.Dtos;
using DnhySpace.Dashboard.Dtos;
using DnhySpace.Posts;
using DnhySpace.Schedules;
using DnhySpace.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace DnhySpace.Dashboard;

[Authorize(DnhySpacePermissions.Owner)]
public class DashboardAppService : DnhySpaceAppService, IDashboardAppService
{
    private readonly IPostRepository _postRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly IPostLikeRepository _postLikeRepository;
    private readonly IScheduleItemRepository _scheduleItemRepository;

    public DashboardAppService(
        IPostRepository postRepository,
        ICommentRepository commentRepository,
        IPostLikeRepository postLikeRepository,
        IScheduleItemRepository scheduleItemRepository)
    {
        _postRepository = postRepository;
        _commentRepository = commentRepository;
        _postLikeRepository = postLikeRepository;
        _scheduleItemRepository = scheduleItemRepository;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        var now = Clock.Now;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var weekStart = now.Date.AddDays(-6);

        var recentComments = await _commentRepository.GetRecentAsync(5);

        return new DashboardSummaryDto
        {
            NoteCountThisMonth = await _postRepository.GetCountAsync(PostType.Note, monthStart),
            ManuscriptCountThisMonth = await _postRepository.GetCountAsync(PostType.Manuscript, monthStart),
            ThoughtCountThisMonth = await _postRepository.GetCountAsync(PostType.Thought, monthStart),
            PublicCount = await _postRepository.GetAdminCountAsync(visibility: PostVisibility.Public),
            PrivateCount = await _postRepository.GetAdminCountAsync(visibility: PostVisibility.Private),
            PendingScheduleCount = await _scheduleItemRepository.GetPendingCountAsync(now),
            CompletedScheduleCount = await _scheduleItemRepository.GetCompletedCountAsync(weekStart),
            TotalCommentCount = await _commentRepository.GetTotalCountAsync(),
            TotalLikeCount = await _postLikeRepository.GetTotalCountAsync(),
            RecentComments = recentComments.Select(x => new CommentDto
            {
                Id = x.Id,
                PostId = x.PostId,
                AuthorGithubId = x.AuthorGithubId,
                AuthorLogin = x.AuthorLogin,
                AuthorName = x.AuthorName,
                AuthorAvatarUrl = x.AuthorAvatarUrl,
                Content = x.Content,
                CreationTime = x.CreationTime
            }).ToList()
        };
    }
}
