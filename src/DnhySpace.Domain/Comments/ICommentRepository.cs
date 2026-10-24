using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace DnhySpace.Comments;

public interface ICommentRepository : IRepository<Comment, Guid>
{
    Task<List<Comment>> GetListAsync(
        Guid postId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default);

    Task<long> GetCountAsync(Guid postId, CancellationToken cancellationToken = default);

    Task<Dictionary<Guid, int>> GetCountsAsync(
        IReadOnlyCollection<Guid> postIds,
        CancellationToken cancellationToken = default);

    Task<long> GetTotalCountAsync(CancellationToken cancellationToken = default);

    Task<List<Comment>> GetRecentAsync(
        int maxResultCount,
        CancellationToken cancellationToken = default);
}
