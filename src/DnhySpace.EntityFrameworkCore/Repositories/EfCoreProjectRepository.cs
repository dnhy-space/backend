using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DnhySpace.Projects;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace DnhySpace.EntityFrameworkCore.Repositories;

public class EfCoreProjectRepository
    : EfCoreRepository<DnhySpaceDbContext, Project, Guid>, IProjectRepository
{
    public EfCoreProjectRepository(IDbContextProvider<DnhySpaceDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<Project>> GetListAsync(CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();

        return await query
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.CreationTime)
            .ToListAsync(cancellationToken);
    }
}
