using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace DnhySpace.Schedules;

public interface IScheduleItemRepository : IRepository<ScheduleItem, Guid>
{
    Task<List<ScheduleItem>> GetListAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default);

    Task<List<ScheduleItem>> GetUpcomingAsync(
        DateTime from,
        int maxResultCount,
        CancellationToken cancellationToken = default);

    Task<long> GetPendingCountAsync(DateTime now, CancellationToken cancellationToken = default);

    Task<long> GetCompletedCountAsync(DateTime from, CancellationToken cancellationToken = default);
}
