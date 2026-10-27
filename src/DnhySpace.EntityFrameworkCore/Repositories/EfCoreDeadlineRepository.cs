using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DnhySpace.Deadlines;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace DnhySpace.EntityFrameworkCore.Repositories;

public class EfCoreDeadlineRepository
    : EfCoreRepository<DnhySpaceDbContext, Deadline, Guid>, IDeadlineRepository
{
    public EfCoreDeadlineRepository(IDbContextProvider<DnhySpaceDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<Deadline>> GetListAsync(CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();

        return await query
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<DateTime?> GetLastChangedAtAsync(CancellationToken cancellationToken = default)
    {
        var query = (await GetQueryableAsync()).IgnoreQueryFilters();

        return await query
            .Select(x => (DateTime?)(x.DeletionTime ?? x.LastModificationTime ?? x.CreationTime))
            .MaxAsync(cancellationToken);
    }
}
