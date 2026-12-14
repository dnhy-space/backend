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

public class EfCorePostCollectionRepository
    : EfCoreRepository<DnhySpaceDbContext, PostCollection, Guid>, IPostCollectionRepository
{
    public EfCorePostCollectionRepository(IDbContextProvider<DnhySpaceDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<PostCollection>> GetOrderedListAsync(
        PostCollectionKind? kind = null,
        CancellationToken cancellationToken = default)
    {
        var query = await GetQueryableAsync();

        if (kind.HasValue)
        {
            query = query.Where(x => x.Kind == kind.Value);
        }

        return await query
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.CreationTime)
            .ToListAsync(cancellationToken);
    }
}
