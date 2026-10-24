using System.Threading.Tasks;

namespace DnhySpace.Data;

public interface IDnhySpaceDbSchemaMigrator
{
    Task MigrateAsync();
}
