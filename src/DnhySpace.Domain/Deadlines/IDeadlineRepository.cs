using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace DnhySpace.Deadlines;

public interface IDeadlineRepository : IRepository<Deadline, Guid>
{
    Task<List<Deadline>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>最近一次变更时间（含已软删除的记录）。</summary>
    Task<DateTime?> GetLastChangedAtAsync(CancellationToken cancellationToken = default);
}
