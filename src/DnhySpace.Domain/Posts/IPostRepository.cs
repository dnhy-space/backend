using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Volo.Abp.Domain.Repositories;

namespace DnhySpace.Posts;

public interface IPostRepository : IRepository<Post, Guid>
{
    Task<List<Post>> GetPublicListAsync(
        int skipCount,
        int maxResultCount,
        PostType? type = null,
        DateTime? from = null,
        DateTime? to = null,
        Guid? collectionId = null,
        CancellationToken cancellationToken = default);

    Task<long> GetPublicCountAsync(
        PostType? type = null,
        DateTime? from = null,
        DateTime? to = null,
        Guid? collectionId = null,
        CancellationToken cancellationToken = default);

    Task<Post?> FindPublicAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<Post>> GetAdminListAsync(
        int skipCount,
        int maxResultCount,
        string? filter = null,
        PostType? type = null,
        PostVisibility? visibility = null,
        bool? isArchived = null,
        Guid? collectionId = null,
        CancellationToken cancellationToken = default);

    Task<long> GetAdminCountAsync(
        string? filter = null,
        PostType? type = null,
        PostVisibility? visibility = null,
        bool? isArchived = null,
        Guid? collectionId = null,
        CancellationToken cancellationToken = default);

    Task<long> GetCountAsync(
        PostType? type,
        DateTime? from = null,
        CancellationToken cancellationToken = default);

    /// <summary>最近一次变更时间（含已软删除的记录）。</summary>
    Task<DateTime?> GetLastChangedAtAsync(CancellationToken cancellationToken = default);
}
