using DnhySpace.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace DnhySpace.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(DnhySpaceEntityFrameworkCoreModule),
    typeof(DnhySpaceApplicationContractsModule)
    )]
public class DnhySpaceDbMigratorModule : AbpModule
{
}
