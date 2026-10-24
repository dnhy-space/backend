using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DnhySpace.Schedules;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace DnhySpace.EntityFrameworkCore.Repositories;

public class EfCoreScheduleItemRepository
    : EfCoreRepository<DnhySpaceDbContext, ScheduleItem, Guid>, IScheduleItemRepository
{
    public EfCoreScheduleItemRepository(IDbContextProvider<DnhySpaceDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<ScheduleItem>> GetListAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();

        return await query
            .AsNoTracking()
            .Where(x => x.StartTime >= from && x.StartTime <= to)
            .OrderBy(x => x.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ScheduleItem>> GetUpcomingAsync(
        DateTime from,
        int maxResultCount,
        CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();

        return await query
            .AsNoTracking()
            .Where(x => !x.IsCompleted && x.StartTime >= from)
            .OrderBy(x => x.StartTime)
            .Take(maxResultCount)
            .ToListAsync(cancellationToken);
    }

    public async Task<long> GetPendingCountAsync(DateTime now, CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();
        return await query.LongCountAsync(x => !x.IsCompleted && x.StartTime >= now, cancellationToken);
    }

    public async Task<long> GetCompletedCountAsync(DateTime from, CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();
        return await query.LongCountAsync(x => x.IsCompleted && x.StartTime >= from, cancellationToken);
    }
}
