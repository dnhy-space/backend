using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace DnhySpace.Posts;

public interface IPostLikeRepository : IRepository<PostLike, Guid>
{
    Task<PostLike?> FindAsync(
        Guid postId,
        long githubUserId,
        CancellationToken cancellationToken = default);

    Task<int> GetCountAsync(Guid postId, CancellationToken cancellationToken = default);

    Task<Dictionary<Guid, int>> GetCountsAsync(
        IReadOnlyCollection<Guid> postIds,
        CancellationToken cancellationToken = default);

    Task<long> GetTotalCountAsync(CancellationToken cancellationToken = default);

    Task<HashSet<Guid>> GetLikedPostIdsAsync(
        long githubUserId,
        IReadOnlyCollection<Guid> postIds,
        CancellationToken cancellationToken = default);
}
