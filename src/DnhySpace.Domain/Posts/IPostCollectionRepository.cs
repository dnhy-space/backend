using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace DnhySpace.Posts;

public interface IPostCollectionRepository : IRepository<PostCollection, Guid>
{
    Task<List<PostCollection>> GetOrderedListAsync(
        PostCollectionKind? kind = null,
        CancellationToken cancellationToken = default);
}
