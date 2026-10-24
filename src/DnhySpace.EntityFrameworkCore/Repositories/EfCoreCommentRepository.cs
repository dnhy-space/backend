using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DnhySpace.Comments;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace DnhySpace.EntityFrameworkCore.Repositories;

public class EfCoreCommentRepository : EfCoreRepository<DnhySpaceDbContext, Comment, Guid>, ICommentRepository
{
    public EfCoreCommentRepository(IDbContextProvider<DnhySpaceDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<Comment>> GetListAsync(
        Guid postId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();

        return await query
            .AsNoTracking()
            .Where(x => x.PostId == postId)
            .OrderByDescending(x => x.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(cancellationToken);
    }

    public async Task<long> GetCountAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();
        return await query.LongCountAsync(x => x.PostId == postId, cancellationToken);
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

    public async Task<List<Comment>> GetRecentAsync(
        int maxResultCount,
        CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();

        return await query
            .AsNoTracking()
            .OrderByDescending(x => x.CreationTime)
            .Take(maxResultCount)
            .ToListAsync(cancellationToken);
    }
}
