using Volo.Abp.Modularity;

namespace DnhySpace;

[DependsOn(
    typeof(DnhySpaceDomainModule),
    typeof(DnhySpaceTestBaseModule)
)]
public class DnhySpaceDomainTestModule : AbpModule
{

}
