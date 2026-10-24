using Volo.Abp.Modularity;

namespace DnhySpace;

[DependsOn(
    typeof(DnhySpaceApplicationModule),
    typeof(DnhySpaceDomainTestModule)
)]
public class DnhySpaceApplicationTestModule : AbpModule
{

}
