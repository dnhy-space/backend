using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace DnhySpace.Data;

/* This is used if database provider does't define
 * IDnhySpaceDbSchemaMigrator implementation.
 */
public class NullDnhySpaceDbSchemaMigrator : IDnhySpaceDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
