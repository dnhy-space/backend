using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DnhySpace.Posts;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace DnhySpace.EntityFrameworkCore.Repositories;

public class EfCorePostLikeRepository : EfCoreRepository<DnhySpaceDbContext, PostLike, Guid>, IPostLikeRepository
{
    public EfCorePostLikeRepository(IDbContextProvider<DnhySpaceDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<PostLike?> FindAsync(
        Guid postId,
        long githubUserId,
        CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();
        return await query.FirstOrDefaultAsync(
            x => x.PostId == postId && x.GithubUserId == githubUserId,
            cancellationToken);
    }

    public async Task<int> GetCountAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();
        return await query.CountAsync(x => x.PostId == postId, cancellationToken);
    }

    public async Task<Dictionary<Guid, int>> GetCountsAsync(
        IReadOnlyCollection<Guid> postIds,
        CancellationToken cancellationToken = default)
    {
        if (postIds.Count == 0)
        {
            return new Dictionary<Guid, int>();
        }

        var query = await GetQueryableAsync();

        return await query
            .Where(x => postIds.Contains(x.PostId))
            .GroupBy(x => x.PostId)
            .Select(g => new { PostId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PostId, x => x.Count, cancellationToken);
    }

    public async Task<long> GetTotalCountAsync(CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();
        return await query.LongCountAsync(cancellationToken);
    }

    public async Task<HashSet<Guid>> GetLikedPostIdsAsync(
        long githubUserId,
        IReadOnlyCollection<Guid> postIds,
        CancellationToken cancellationToken = default)
    {
        if (postIds.Count == 0)
        {
            return new HashSet<Guid>();
        }

        var query = await GetQueryableAsync();

        var ids = await query
            .Where(x => x.GithubUserId == githubUserId && postIds.Contains(x.PostId))
            .Select(x => x.PostId)
            .ToListAsync(cancellationToken);

        return ids.ToHashSet();
    }
}
