using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace DnhySpace.Projects;

public interface IProjectRepository : IRepository<Project, Guid>
{
    Task<List<Project>> GetListAsync(CancellationToken cancellationToken = default);
}
