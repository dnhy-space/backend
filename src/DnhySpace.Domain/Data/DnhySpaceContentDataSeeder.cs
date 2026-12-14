using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DnhySpace.Deadlines;
using DnhySpace.Posts;
using DnhySpace.Schedules;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace DnhySpace.Data;

/// <summary>
/// 首次启动时写入少量示例内容，方便前后台联调。
/// </summary>
public class DnhySpaceContentDataSeeder : IDataSeedContributor, ITransientDependency
{
    private readonly IPostRepository _postRepository;
    private readonly IPostCollectionRepository _postCollectionRepository;
    private readonly IScheduleItemRepository _scheduleItemRepository;
    private readonly IDeadlineRepository _deadlineRepository;
    private readonly IGuidGenerator _guidGenerator;
    private readonly IClock _clock;

    public DnhySpaceContentDataSeeder(
        IPostRepository postRepository,
        IPostCollectionRepository postCollectionRepository,
        IScheduleItemRepository scheduleItemRepository,
        IDeadlineRepository deadlineRepository,
        IGuidGenerator guidGenerator,
        IClock clock)
    {
        _postRepository = postRepository;
        _postCollectionRepository = postCollectionRepository;
        _scheduleItemRepository = scheduleItemRepository;
        _deadlineRepository = deadlineRepository;
        _guidGenerator = guidGenerator;
        _clock = clock;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        if (context.TenantId.HasValue)
        {
            return;
        }

        var now = _clock.Now;

        await SeedDeadlinesAsync(now);
        var columns = await SeedCollectionsAsync();

        if (await _postRepository.GetCountAsync(null) > 0)
        {
            return;
        }

        await _postRepository.InsertAsync(
            new Post(
                _guidGenerator.Create(),
                PostType.Note,
                "开始记录的第一天",
                """
                今天把个人空间的雏形搭了起来。

                ## 今天做了什么

                - 用 Next.js 写了公开的时间线
                - 用 ABP 搭了内容与日程的接口
                - 把 PostgreSQL 跑在 Docker 里

                > 先让东西跑起来，再慢慢打磨细节。

                ```csharp
                Console.WriteLine("hello, dnhy-space");
                ```
                """,
                PostVisibility.Public,
                now.AddHours(-3))
                .SetCollection(columns.FirstOrDefault(x => x.Kind == PostCollectionKind.Column)?.Id),
            autoSave: true);

        await _postRepository.InsertAsync(
            new Post(
                _guidGenerator.Create(),
                PostType.Thought,
                null,
                "把复杂的事情拆小，是让进度可见的最快方式。",
                PostVisibility.Public,
                now.AddDays(-1)),
            autoSave: true);

        await _postRepository.InsertAsync(
            new Post(
                _guidGenerator.Create(),
                PostType.Note,
                "只给自己看的一页",
                "这条内容默认是私密的，访客访问详情会得到 404。可以在后台随时切换为公开。",
                PostVisibility.Private,
                now.AddDays(-2))
                .SetCollection(columns.FirstOrDefault(x => x.Kind == PostCollectionKind.Column)?.Id),
            autoSave: true);

        await _postRepository.InsertAsync(
            new Post(
                _guidGenerator.Create(),
                PostType.Manuscript,
                "从零搭建个人空间",
                """
                把 ABP、Next.js 和 PostgreSQL 拼在一起，做一个只写给自己看的空间。

                ## 为什么是现在

                想法很多，但只有写下来才会变成可以回看的东西。
                """,
                PostVisibility.Public,
                now.AddDays(-5)),
            autoSave: true);

        await _scheduleItemRepository.InsertAsync(
            new ScheduleItem(
                _guidGenerator.Create(),
                "整理本周计划",
                now.Date.AddHours(9),
                now.Date.AddHours(10)),
            autoSave: true);

        await _scheduleItemRepository.InsertAsync(
            new ScheduleItem(
                _guidGenerator.Create(),
                "写一篇周记",
                now.Date.AddDays(1).AddHours(20),
                now.Date.AddDays(1).AddHours(21),
                notes: "围绕这周完成的三件事展开。"),
            autoSave: true);
    }

    private async Task<List<PostCollection>> SeedCollectionsAsync()
    {
        var existing = await _postCollectionRepository.GetOrderedListAsync();
        if (existing.Count > 0)
        {
            return existing;
        }

        var collections = new List<PostCollection>
        {
            new(_guidGenerator.Create(), PostCollectionKind.Column, "年终总结", "📝",
                "每年一封，写给当时的自己。把一年里要紧的、不要紧的都翻出来看一遍。", 1),
            new(_guidGenerator.Create(), PostCollectionKind.Column, "技术手记", "🧩",
                "开发过程中踩过的坑、读过的源码和沉淀下来的经验。", 2),
            new(_guidGenerator.Create(), PostCollectionKind.Category, "技术", "💻",
                "偏工程与实现的长文。", 3),
            new(_guidGenerator.Create(), PostCollectionKind.Category, "思考", "💭",
                "关于生活、选择与长期主义的记录。", 4)
        };

        await _postCollectionRepository.InsertManyAsync(collections, autoSave: true);
        return collections;
    }

    private async Task SeedDeadlinesAsync(DateTime now)
    {
        if (await _deadlineRepository.GetCountAsync() > 0)
        {
            return;
        }

        await _deadlineRepository.InsertAsync(
            new Deadline(
                _guidGenerator.Create(),
                "dnhy-space 视觉改版",
                now.Date.AddDays(-5),
                now.Date.AddDays(14),
                "把时间线与详情页的动效统一，保持克制的黑白灰。",
                "#0070f3",
                1),
            autoSave: true);

        await _deadlineRepository.InsertAsync(
            new Deadline(
                _guidGenerator.Create(),
                "整理今年的手记归档",
                now.Date.AddDays(-10),
                now.Date.AddDays(2),
                "补齐缺失的封面图，并检查私密内容。",
                "#8b5cf6",
                2),
            autoSave: true);

        await _deadlineRepository.InsertAsync(
            new Deadline(
                _guidGenerator.Create(),
                "旧站点内容迁移",
                now.Date.AddDays(-30),
                now.Date.AddDays(-3),
                "历史文章已经全部迁移完成，留作过期状态的展示样例。",
                "#71717a",
                3),
            autoSave: true);
    }
}
