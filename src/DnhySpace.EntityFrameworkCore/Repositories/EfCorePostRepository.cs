using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DnhySpace.Posts;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace DnhySpace.EntityFrameworkCore.Repositories;

public class EfCorePostRepository : EfCoreRepository<DnhySpaceDbContext, Post, Guid>, IPostRepository
{
    public EfCorePostRepository(IDbContextProvider<DnhySpaceDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<Post>> GetPublicListAsync(
        int skipCount,
        int maxResultCount,
        PostType? type = null,
        DateTime? from = null,
        DateTime? to = null,
        Guid? collectionId = null,
        CancellationToken cancellationToken = default)
    {
        var query = await GetPublicQueryAsync(type, from, to, collectionId, cancellationToken);

        return await query
            .OrderByDescending(x => x.OccurredAt)
            .ThenByDescending(x => x.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(cancellationToken);
    }

    public async Task<long> GetPublicCountAsync(
        PostType? type = null,
        DateTime? from = null,
        DateTime? to = null,
        Guid? collectionId = null,
        CancellationToken cancellationToken = default)
    {
        var query = await GetPublicQueryAsync(type, from, to, collectionId, cancellationToken);
        return await query.LongCountAsync(cancellationToken);
    }

    public async Task<Post?> FindPublicAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();
        return await query
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id && x.Visibility == PostVisibility.Public && !x.IsArchived,
                cancellationToken);
    }

    public async Task<List<Post>> GetAdminListAsync(
        int skipCount,
        int maxResultCount,
        string? filter = null,
        PostType? type = null,
        PostVisibility? visibility = null,
        bool? isArchived = null,
        Guid? collectionId = null,
        CancellationToken cancellationToken = default)
    {
        var query = await GetAdminQueryAsync(filter, type, visibility, isArchived, collectionId, cancellationToken);

        return await query
            .OrderByDescending(x => x.OccurredAt)
            .ThenByDescending(x => x.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(cancellationToken);
    }

    public async Task<long> GetAdminCountAsync(
        string? filter = null,
        PostType? type = null,
        PostVisibility? visibility = null,
        bool? isArchived = null,
        Guid? collectionId = null,
        CancellationToken cancellationToken = default)
    {
        var query = await GetAdminQueryAsync(filter, type, visibility, isArchived, collectionId, cancellationToken);
        return await query.LongCountAsync(cancellationToken);
    }

    public async Task<long> GetCountAsync(
        PostType? type,
        DateTime? from = null,
        CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();

        if (type.HasValue)
        {
            query = query.Where(x => x.Type == type.Value);
        }

        if (from.HasValue)
        {
            query = query.Where(x => x.OccurredAt >= from.Value);
        }

        return await query.LongCountAsync(cancellationToken);
    }

    public async Task<DateTime?> GetLastChangedAtAsync(CancellationToken cancellationToken = default)
    {
        var query = (await GetQueryableAsync()).IgnoreQueryFilters();

        return await query
            .Select(x => (DateTime?)(x.DeletionTime ?? x.LastModificationTime ?? x.CreationTime))
            .MaxAsync(cancellationToken);
    }

    private async Task<IQueryable<Post>> GetPublicQueryAsync(
        PostType? type,
        DateTime? from,
        DateTime? to,
        Guid? collectionId,
        CancellationToken cancellationToken)
    {
        var query = (await GetQueryableAsync())
            .AsNoTracking()
            .Where(x => x.Visibility == PostVisibility.Public && !x.IsArchived);

        if (type.HasValue)
        {
            query = query.Where(x => x.Type == type.Value);
        }

        if (from.HasValue)
        {
            query = query.Where(x => x.OccurredAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(x => x.OccurredAt <= to.Value);
        }

        if (collectionId.HasValue)
        {
            query = query.Where(x => x.CollectionId == collectionId.Value);
        }

        return query;
    }

    private async Task<IQueryable<Post>> GetAdminQueryAsync(
        string? filter,
        PostType? type,
        PostVisibility? visibility,
        bool? isArchived,
        Guid? collectionId,
        CancellationToken cancellationToken)
    {
        var query = (await GetQueryableAsync()).AsNoTracking();

        if (!filter.IsNullOrWhiteSpace())
        {
            var pattern = $"%{filter!.Trim()}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Title, pattern) ||
                EF.Functions.ILike(x.Content, pattern));
        }

        if (type.HasValue)
        {
            query = query.Where(x => x.Type == type.Value);
        }

        if (visibility.HasValue)
        {
            query = query.Where(x => x.Visibility == visibility.Value);
        }

        if (isArchived.HasValue)
        {
            query = query.Where(x => x.IsArchived == isArchived.Value);
        }

        if (collectionId.HasValue)
        {
            query = query.Where(x => x.CollectionId == collectionId.Value);
        }

        return query;
    }
}
